# AddisEats.Api

ASP.NET Core Web API for **Addis Eats** (Week 11 Capstone — Restaurants & Menu API).

## Swagger UI
- Swagger UI: `http://localhost:5176/swagger`
- OpenAPI JSON: `http://localhost:5176/openapi/v1.json`

## Project Structure
- `Controllers/` — HTTP endpoints (`RestaurantsController`, `MenuController`, `HealthController`, `PaymentsController`, `DeliveryController`)
- `Models/` — Domain entities (`Restaurant`)
- `DTOs/` — Public response/request contracts (`RestaurantDto`, `MenuItemDto`, `CreateMenuItemRequest`) and `ToDto()` mapping
- `Services/` — Scoped services & seed data (`IRestaurantService` / `RestaurantService`, `RestaurantSeedData`, `IMenuService` / `MenuService`)
- `Options/` — Strongly-typed configuration (`DeliveryOptions`, `MenuOptions`)

## Endpoints

| Method | Path | Query Parameters | Purpose | Success | Failure |
|--------|------|------------------|---------|---------|---------|
| `GET` | `/api/v1/restaurants` | `area` (optional), `page` (default `1`), `limit` (default `10`) | List restaurants (DTOs only; omits `OwnerPhone` & `CommissionRate`) | `200 OK` | `400 Bad Request` |
| `GET` | `/api/v1/restaurants/{id}` | — | Retrieve a single restaurant by ID | `200 OK` | `404 Not Found` |
| `GET` | `/api/v1/restaurants/{id}/menu` | — | Retrieve a restaurant's menu (`[]` if empty, `404` if restaurant missing) | `200 OK` | `404 Not Found` |
| `GET` | `/api/v1/menu` | `category` (optional), `page` (default `1`), `pageSize` (default from `MenuOptions`) | List menu items | `200 OK` | `400 Bad Request` |
| `GET` | `/api/v1/menu/{id}` | — | Retrieve a single menu item by ID | `200 OK` | `404 Not Found` |
| `POST` | `/api/v1/menu` | — | Create a menu item (returns `Location` header) | `201 Created` | `400 Bad Request` |
| `GET` | `/api/v1/health` | — | Returns UTC time (`IClock`) and environment name | `200 OK` | `500` |
| `GET` | `/api/v1/health/secure` | — | Protected endpoint verifying auth middleware order | `200 OK` | `401 Unauthorized` |
| `GET` | `/api/v1/payments/provider` | `amountEtb` (optional) | Previews active `IPaymentProvider` | `200 OK` | `500` |
| `GET` | `/api/v1/delivery/options` | — | Returns bound `DeliveryOptions` | `200 OK` | `500` |

## CORS
Configured for Module 3 React/Next.js frontends at `http://localhost:3000` and `http://localhost:5173`.

## Run
```bash
dotnet run --project module-04-backend/mini-project/AddisEats.Api/AddisEats.Api.csproj
```
