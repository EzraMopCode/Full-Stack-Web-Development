// Register services first, then build the request pipeline.
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.Configure<AddisEats.Api.Options.DeliveryOptions>(
    builder.Configuration.GetSection("Delivery"));
builder.Services.AddScoped<AddisEats.Api.Services.IClock, AddisEats.Api.Services.SystemClock>();
builder.Services.AddScoped<AddisEats.Api.Services.IPaymentProvider, AddisEats.Api.Services.CbeBirrProvider>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
