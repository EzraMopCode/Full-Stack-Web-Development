# Day 06 (Day 56) — Routing & Controllers (Week 12 Capstone)

## Exercise 1: `:int` Route Constraints
Every `{id}` route segment in [`RestaurantsController`](../../mini-project/AddisEats.Api/Controllers/RestaurantsController.cs), [`MenuController`](../../mini-project/AddisEats.Api/Controllers/MenuController.cs), and [`OrdersController`](../../mini-project/AddisEats.Api/Controllers/OrdersController.cs) uses `:int`.
- `GET /api/v1/restaurants/abc` → `404 Not Found` (route does not match, rather than `400` model-binding error).
- `GET /api/v1/menu/abc` → `404 Not Found`.

---

## Exercise 2: Mismatched Route Parameter Name

When `[HttpGet("{restaurantId:int}")]` was paired with `GetById(int id)`, calling `GET /api/v1/restaurants/1` returned:

```text
Status=404 Body={"error":"Restaurant 0 was not found."}
```

**Why it is not a compile error:** Route templates are plain strings evaluated at runtime by ASP.NET Core model binding, so the C# compiler does not check that `{restaurantId}` matches the method parameter name `id` (causing `id` to fall back to `default(int)` = `0`).
