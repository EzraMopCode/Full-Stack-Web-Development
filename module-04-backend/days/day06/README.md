# Day 06 (Day 56) — Routing & Controllers (Week 12 Capstone)

## Exercise 1: `:int` Route Constraints
Every `{id}` route segment in [`RestaurantsController`](../../mini-project/AddisEats.Api/Controllers/RestaurantsController.cs), [`MenuController`](../../mini-project/AddisEats.Api/Controllers/MenuController.cs), and [`OrdersController`](../../mini-project/AddisEats.Api/Controllers/OrdersController.cs) uses `:int`.
- `GET /api/v1/restaurants/abc` → `404 Not Found` (route does not match, rather than `400` model-binding error).
- `GET /api/v1/menu/abc` → `404 Not Found`.
