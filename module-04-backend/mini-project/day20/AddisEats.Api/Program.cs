using System.Text.Json;
using System.Text.Json.Serialization;

// Register services first, then build the request pipeline.
var builder = WebApplication.CreateBuilder(args);
// Fail at startup, not on one unlucky endpoint: missing
// registrations and captive scoped services surface now.
builder.Host.UseDefaultServiceProvider(o =>
{
    o.ValidateScopes = true;
    o.ValidateOnBuild = true;
});
// Do not advertise the framework in a Server header.
builder.WebHost.ConfigureKestrel(o =>
{
    o.AddServerHeader = false;
    o.Limits.MaxRequestBodySize = 6 * 1024 * 1024;   // endpoint caps at 5 MB
});

builder.Services.AddScoped<AddisEats.Api.Filters.AuditActionFilter>();
builder.Services.AddControllers(o =>
    o.Filters.AddService<AddisEats.Api.Filters.AuditActionFilter>())
    .AddJsonOptions(o =>
{
    o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    o.JsonSerializerOptions.DefaultIgnoreCondition
        = JsonIgnoreCondition.WhenWritingNull;
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
// The automatic 400 keeps the ProblemDetails shape and gains
// our catalogue code, so clients need one error path.
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(o =>
{
    o.InvalidModelStateResponseFactory = ctx =>
    {
        var pd = new Microsoft.AspNetCore.Mvc.ValidationProblemDetails(
            ctx.ModelState) { Status = 400 };
        pd.Extensions["code"] = "VALIDATION_FAILED";
        pd.Extensions["traceId"] = ctx.HttpContext.TraceIdentifier;
        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(pd);
    };
});
// Named origins from configuration: development keeps the
// Vite origin, production must not. CORS protects the user,
// not the API — curl ignores it entirely.
var corsOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? Array.Empty<string>();
builder.Services.AddCors(o => o.AddPolicy("frontend", p =>
    p.WithOrigins(corsOrigins)
     .WithMethods("GET", "POST", "PATCH", "DELETE")
     .WithHeaders("Authorization", "Content-Type")
     .AllowCredentials()));
var jwt = builder.Configuration
    .GetSection("Jwt").Get<AddisEats.Api.Options.JwtOptions>()!;
if (string.IsNullOrWhiteSpace(jwt.SigningKey) ||
    jwt.SigningKey.Length < 32)
    throw new InvalidOperationException(
        "Jwt:SigningKey is missing or too short. Set it with " +
        "dotnet user-secrets set \"Jwt:SigningKey\" \"<long random>\" " +
        "in development, or the Jwt__SigningKey environment " +
        "variable in production. Never commit it.");
builder.Services
    .AddAuthentication(
        Microsoft.AspNetCore.Authentication.JwtBearer
            .JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        // A WebSocket cannot send an Authorization header, so
        // the token travels in the query string — for /hubs
        // paths only, because URLs get logged and a logged
        // token is a working credential.
        o.Events = new Microsoft.AspNetCore.Authentication
            .JwtBearer.JwtBearerEvents
        {
            OnMessageReceived = ctx =>
            {
                var token = ctx.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(token) &&
                    ctx.HttpContext.Request.Path
                        .StartsWithSegments("/hubs"))
                    ctx.Token = token;
                return Task.CompletedTask;
            }
        };
        o.TokenValidationParameters = new()
        {
        ValidateIssuer = true,            ValidIssuer = jwt.Issuer,
        ValidateAudience = true,          ValidAudience = jwt.Audience,
        ValidateLifetime = true,          ClockSkew = TimeSpan.FromSeconds(30),
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens
            .SymmetricSecurityKey(
                System.Text.Encoding.UTF8.GetBytes(jwt.SigningKey))
        };
    });
builder.Services.AddOptions<AddisEats.Api.Options.DeliveryOptions>()
    .Bind(builder.Configuration.GetSection("Delivery"))
    .ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddScoped<AddisEats.Api.Services.IClock, AddisEats.Api.Services.SystemClock>();
builder.Services.AddScoped<AddisEats.Api.Services.IPaymentProvider, AddisEats.Api.Services.CbeBirrProvider>();
builder.Services.AddScoped<AddisEats.Api.Services.IMenuService, AddisEats.Api.Services.MenuService>();
builder.Services.AddScoped<AddisEats.Api.Services.IRestaurantService, AddisEats.Api.Services.RestaurantService>();
builder.Services.AddScoped<AddisEats.Api.Services.IOrderService, AddisEats.Api.Services.OrderService>();
builder.Services.AddScoped<AddisEats.Api.Services.TokenService>();
builder.Services.AddScoped<AddisEats.Api.Services.IAuthService, AddisEats.Api.Services.AuthService>();
builder.Services.AddOptions<AddisEats.Api.Options.JwtOptions>()
    .Bind(builder.Configuration.GetSection("Jwt"))
    .ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddOptions<AddisEats.Api.Options.MenuOptions>()
    .Bind(builder.Configuration.GetSection("Menu"))
    .ValidateDataAnnotations().ValidateOnStart();
builder.Services.AddAuthorization(o =>
{
    // Every endpoint requires a token unless it opts out with
    // [AllowAnonymous]. Forgetting protection becomes a loud 401
    // instead of a silent security hole.
    // AND, which attributes cannot express: role AND claim.
    o.AddPolicy("VerifiedRestaurant", p => p
        .RequireRole("Restaurant")
        .RequireClaim("verified", "true"));
    o.FallbackPolicy = new Microsoft.AspNetCore.Authorization
        .AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});
builder.Services.AddSingleton<
    Microsoft.AspNetCore.Authorization.IAuthorizationHandler,
    AddisEats.Api.Authorization.OrderOwnerHandler>();
builder.Services.AddSingleton<
    Microsoft.AspNetCore.Authorization.IAuthorizationHandler,
    AddisEats.Api.Authorization.RestaurantOrderHandler>();
builder.Services.AddSingleton<
    Microsoft.AspNetCore.Authorization.IAuthorizationHandler,
    AddisEats.Api.Authorization.CourierOrderHandler>();
builder.Services.AddRateLimiter(o =>
{
    o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    o.OnRejected = async (ctx, token) =>
    {
        // Always Retry-After, or clients retry immediately.
        ctx.HttpContext.Response.Headers.RetryAfter = "60";
        await ctx.HttpContext.Response.WriteAsync(
            "Too many requests. Retry after 60 seconds.", token);
    };
    // Partition by user where a token exists: carrier-grade
    // address sharing means an IP-only limit can lock out a
    // whole neighbourhood for one script.
    o.AddPolicy("auth", ctx =>
        System.Threading.RateLimiting.RateLimitPartition
            .GetFixedWindowLimiter(
                ctx.User.FindFirst("sub")?.Value
                    ?? ctx.Connection.RemoteIpAddress?.ToString()
                    ?? "unknown",
                _ => new System.Threading.RateLimiting
                    .FixedWindowRateLimiterOptions
                {
                    PermitLimit = 5,
                    Window = TimeSpan.FromMinutes(1)
                }));
    o.AddPolicy("orders", ctx =>
        System.Threading.RateLimiting.RateLimitPartition
            .GetFixedWindowLimiter(
                ctx.User.FindFirst("sub")?.Value
                    ?? ctx.Connection.RemoteIpAddress?.ToString()
                    ?? "unknown",
                _ => new System.Threading.RateLimiting
                    .FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1)
                }));
});
builder.Services.AddScoped<AddisEats.Api.Storage.IFileStorage,
    AddisEats.Api.Storage.LocalFileStorage>();
builder.Services.AddScoped<AddisEats.Api.Services.PhotoService>();
builder.Services.AddScoped<AddisEats.Api.Notifications.IEmailSender,
    AddisEats.Api.Notifications.FileEmailSender>();
builder.Services.AddScoped<
    AddisEats.Api.Notifications.TemplateRenderer>();
builder.Services.AddScoped<
    AddisEats.Api.Notifications.INotificationChannel,
    AddisEats.Api.Notifications.EmailChannel>();
builder.Services.AddScoped<
    AddisEats.Api.Notifications.INotificationChannel,
    AddisEats.Api.Notifications.SmsChannel>();
builder.Services.AddScoped<
    AddisEats.Api.Notifications.NotificationDispatcher>();
builder.Services.AddSingleton<
    AddisEats.Api.Notifications.IOrderEventRaiser,
    AddisEats.Api.Notifications.OrderNotificationHandler>();
builder.Services.AddSignalR();
builder.Services.AddScoped<AddisEats.Api.Hubs.OrderNotifier>();
builder.Services.AddScoped<AddisEats.Api.Services.ComplaintService>();
builder.Services.AddScoped<AddisEats.Api.Ai.ComplaintClassifier>();
// Typed HttpClient, explicit 10s timeout, key from user
// secrets (Ai:ApiKey) — never the repository, never default.
builder.Services.AddHttpClient<AddisEats.Api.Ai.IAiClient,
    AddisEats.Api.Ai.HostedAiClient>((sp, c) =>
{
    var cfg = sp.GetRequiredService<IConfiguration>();
    c.BaseAddress = new Uri(
        cfg["Ai:BaseUrl"] ?? "https://api.example.com");
    c.Timeout = TimeSpan.FromSeconds(10);
    if (!string.IsNullOrWhiteSpace(cfg["Ai:ApiKey"]))
        c.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer", cfg["Ai:ApiKey"]);
});
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<AddisEats.Api.Jobs.JobQueue>();
builder.Services.AddHostedService<
    AddisEats.Api.Jobs.NotificationWorker>();
builder.Services.AddHostedService<
    AddisEats.Api.Jobs.ScheduledJobs>();
builder.Services.AddSingleton<AddisEats.Api.Jobs.RequestCounter>();
builder.Services.AddHealthChecks();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Addis Eats API",
        Version = "v1",
        Description = "Ordering and delivery for restaurants in " +
            "Addis Ababa. Every error uses the ProblemDetails shape " +
            "with a machine-readable `code` — switch on the code, " +
            "never parse the message. One 409 can mean " +
            "RESTAURANT_CLOSED or ORDER_ALREADY_DELIVERED; only " +
            "the code distinguishes them."
    });
    var xml = $"{System.Reflection.Assembly.GetExecutingAssembly()
        .GetName().Name}.xml";
    o.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xml));
    o.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models
        .OpenApiSecurityScheme
    {
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer", BearerFormat = "JWT",
        Description = "Paste the accessToken from /auth/login."
    });
    o.AddSecurityRequirement(new Microsoft.OpenApi.Models
        .OpenApiSecurityRequirement
    {
        [new Microsoft.OpenApi.Models.OpenApiSecurityScheme
        {
            Reference = new Microsoft.OpenApi.Models
                .OpenApiReference
            {
                Type = Microsoft.OpenApi.Models.ReferenceType
                    .SecurityScheme,
                Id = "Bearer"
            }
        }] = Array.Empty<string>()
    });
});

var app = builder.Build();

// FIRST, before everything else, so it wraps the whole pipeline.
app.UseMiddleware<AddisEats.Api.Middleware.ExceptionHandlingMiddleware>();
app.UseMiddleware<AddisEats.Api.Middleware.SecurityHeadersMiddleware>();
// Id before any logging, so the timing line already carries it.
app.UseMiddleware<AddisEats.Api.Middleware.CorrelationIdMiddleware>();
// Early, so it measures everything below it.
app.UseMiddleware<AddisEats.Api.Middleware.RequestTimingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
if (!app.Environment.IsDevelopment())
    app.UseHsts();   // production only: would pin localhost
app.UseCors("frontend");     // preflight answered before routing
// A branch with its own pipeline: /admin leaves the main chain.
app.Map("/admin", branch =>
{
    branch.UseMiddleware<AddisEats.Api.Middleware.ApiKeyMiddleware>();
    branch.Run(async ctx =>
        await ctx.Response.WriteAsync("Admin area."));
});
app.UseRouting();           // selects the endpoint, does not run it
app.UseRateLimiter();      // after routing, per-endpoint limits
// Authentication (who are you) must run before authorization (are you allowed).
app.UseAuthentication();    // scheme arrives Day 61
app.UseAuthorization();     // policies arrive Day 62
app.MapControllers();       // terminal: controllers run last
app.MapHub<AddisEats.Api.Hubs.OrderHub>("/hubs/orders");
// Alive: do not restart me. Ready: send me traffic. No
// detail exposed publicly.
app.MapHealthChecks("/api/v1/health/live",
    new Microsoft.AspNetCore.Diagnostics.HealthChecks
        .HealthCheckOptions { Predicate = _ => false })
    .AllowAnonymous();
app.MapHealthChecks("/api/v1/health/ready",
    new Microsoft.AspNetCore.Diagnostics.HealthChecks
        .HealthCheckOptions
        { Predicate = c => c.Tags.Contains("ready") })
    .AllowAnonymous();
app.Run();
