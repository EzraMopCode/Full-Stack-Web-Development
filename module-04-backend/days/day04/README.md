# Day 04 (Day 54) — ASP.NET Core Framework Foundations

Exercises 1–8 are implemented in [`AddisEats.Api`](../../mini-project/AddisEats.Api) (one commit per exercise). Below are the recorded runtime observations for Exercises 4, 7, and 8.

## Exercise 4: DI Lifetime Experiment (`CapturedClock`)

Using `CapturedClock` (which captures `DateTime.UtcNow` once in its constructor) and calling `GET /api/v1/health` twice per lifetime:

- **Transient (`AddTransient<IClock, CapturedClock>()`)**: Changes on every resolution and every HTTP request (a brand-new instance is constructed each time `IClock` is requested).
- **Scoped (`AddScoped<IClock, CapturedClock>()`)**:
  - Call 1: `2026-12-08T21:40:30.0261247Z`
  - Call 2: `2026-12-08T21:40:30.3874889Z`
  - Result: Changes between separate HTTP requests (while staying identical within a single request).
- **Singleton (`AddSingleton<IClock, CapturedClock>()`)**:
  - Call 1: `2026-12-08T21:40:13.3102357Z`
  - Call 2: `2026-12-08T21:40:13.3102357Z`
  - Result: Does **not** change across requests.

**Explanation:** Transient creates a fresh instance every time a service is injected, whereas Scoped reuses one instance per HTTP request and creates a new one for the next request. Singleton creates a single instance once for the entire application lifetime and shares it across all requests.

---

## Exercise 7: Missing `AddScoped` Registration Exception

After removing `builder.Services.AddScoped<IPaymentProvider, CbeBirrProvider>();` and calling `GET /api/v1/payments/provider`, the server threw:

```text
System.InvalidOperationException: Unable to resolve service for type 'AddisEats.Api.Services.IPaymentProvider' while attempting to activate 'AddisEats.Api.Controllers.PaymentsController'.
```

**What it told me:** The exact missing interface (`AddisEats.Api.Services.IPaymentProvider`) and the exact controller (`PaymentsController`) that could not be constructed without a DI registration.

---

## Exercise 8: `UseAuthentication` vs `UseAuthorization` Middleware Order

When `app.UseAuthorization()` is placed before `app.UseAuthentication()` on a project with a `[Authorize]` endpoint (`GET /api/v1/health/secure`), requests fail authorization (`401 Unauthorized`) even with valid credentials because `HttpContext.User` has not been populated yet.

**Why order matters:** `UseAuthentication()` must run before `UseAuthorization()` so the middleware identifies who the caller is (`HttpContext.User`) before `UseAuthorization()` decides whether that user is allowed to access the endpoint.
