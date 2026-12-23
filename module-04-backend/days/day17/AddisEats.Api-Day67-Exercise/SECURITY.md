# Security — Addis Eats API

Day 63 threat model, answered against our own endpoints before
changing code. Answers are from reading the code; live hostile
requests are in AddisEats.Api.http and still need a live run.

## Six questions
1. **Without a token?** Browse restaurants/menus, health,
   delivery, register/login/refresh/logout — each genuinely
   public. FallbackPolicy makes everything else 401.
2. **Wrong token?** Courier creating a menu item: 403.
   Restaurant placing an order: 403 (Customer role). Customer
   updating status: 403 (resource handler).
3. **Change the id?** Order 1 read by another customer: 403
   from OrderOwnerHandler (Day 62). Missing order: 404 first.
4. **Extra fields?** `role` on register, `totalEtb` and
   `customerId` on orders are not in the request DTOs, so the
   binder discards them. Role is assigned, totals computed,
   customer id taken from the token.
5. **Far too much?** Page limit clamped 1–50 since Day 57.
   Body size, collection size and request rate were open —
   closed today (exercises 6 and 8).
6. **What does the error tell?** ProblemDetails + code +
   traceId only. No stack trace, no "no such user", generic
   login 401. Server header removed today.

## OWASP API Top 10, one sentence each
1. BOLA — closed Day 62, resource handlers.
2. Broken authentication — closed Day 61, hashed, short-lived,
   rotating refresh, no enumeration.
3. Property level — closed Day 55, DTOs both directions.
4. Resource consumption — closing today: body, collection,
   page and rate caps.
5. Function level — closed Day 62, roles + FallbackPolicy.
6. Business flows — rate limits on auth and ordering today.
7. SSRF — no endpoint fetches a client-chosen URL.
8. Misconfiguration — Swagger dev-only; CORS and headers today.
9. Inventory — one version, v1, nothing old running.
10. Third-party APIs — none consumed yet; payment responses
    must be verified when they arrive.

## Exercise 2 — over-posting role
RegisterRequest declares FullName, Phone, Password only; the
service assigns Role = "Customer". Sending `"role":"Restaurant"`
is discarded by the binder. Already safe before today; hostile
request saved in the .http file. (Expected from code.)

## Exercise 3 — over-posting money and identity
CreateOrderRequest has no totalEtb or customerId field. The
total is computed from menu prices plus delivery fee (2x Doro
Wat at restaurant 1 = 720 ETB, not 1), and CustomerId comes
from the token. Already safe; hostile request saved.

## Exercise 4 — CORS
Named origins from `Cors:AllowedOrigins` configuration, methods
and headers scoped, credentials allowed. No AllowAnyOrigin.
Remove localhost from the production configuration. UseCors
runs before authentication so preflight OPTIONS is answered,
not 401. Frontend origin kept in development config.

## Exercise 5 — Security headers
nosniff, X-Frame-Options DENY, Referrer-Policy no-referrer,
CSP default-src 'none', set in middleware before next; Kestrel
Server header disabled. Screenshot needs the live run.

## Exercise 6 — Payload caps
Request body capped at 2 MB in Kestrel (default was 30 MB);
order items MaxLength 50; page limit already clamped 1–50
since Day 57, documented choice: clamp, not reject. A 10 MB
body is expected to answer 413. (Not observed live.)

## Exercise 7 — Signing key out of the repository
appsettings.json now carries an empty SigningKey; the app
refuses to start without a real one from user secrets
(development) or Jwt__SigningKey (production). The old
development key was committed on Day 61, so it is treated as
leaked and rotated: set a NEW long random value, never reuse
the old one. Reading code unchanged — only the source moved.

## Exercise 8 — Rate limits
Auth 5/minute, placing orders 10/minute, partitioned by user
subject with IP fallback, 429 with Retry-After: 60. Exceeding
either is expected to answer 429. (Not observed live.)

## Capstone — checklist
- Identity: hashed, no enumeration, short tokens, rotating refresh. Yes.
- Permission: explicit protect/anonymous, FallbackPolicy, handlers. Yes.
- Input: no identity/money/permission bound; caps everywhere; DTOs. Yes.
- Transport: HTTPS redirect, HSTS outside development, named CORS,
  four headers, Server removed. Yes.
- Abuse: auth and order rate limits, Retry-After, per-user partition. Yes.
- Secrets: none in the repository; user secrets / environment. Yes,
  old dev key rotated by setting a new one.
- Disclosure: no stack trace, no personal data in logs, traceId. Yes.
- Evidence: six answers above, hostile requests in .http. Yes.
Live hostile-run results still owed: no dotnet on the build
machine, so every expected response above needs one live pass.

## Day 66 — Hub
Hub payloads carry a DTO with id and status only: no token,
entity, phone, address or money ever goes over the socket.
Every group join is authorized with the Day 62 resource
handler and refused with HubException; query-string tokens
are accepted for /hubs paths only.
