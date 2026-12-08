# AddisEats.Api

ASP.NET Core Web API for **Addis Eats** (Day 54 — Framework Foundations & Menu API).

## Swagger UI
- Swagger UI: `http://localhost:5176/swagger`
- OpenAPI JSON: `http://localhost:5176/openapi/v1.json`

## Endpoints

| Method | Path | Purpose | Success | Failure |
|--------|------|---------|---------|---------|
| `GET` | `/api/v1/health` | Returns current UTC time (`IClock`) and environment name | `200 OK` | `500` |
| `GET` | `/api/v1/health/secure` | Protected endpoint verifying auth middleware order | `200 OK` | `401 Unauthorized` |
| `GET` | `/api/v1/payments/provider` | Previews active `IPaymentProvider` (`CbeBirrProvider` / `TeleBirrProvider`) | `200 OK` | `500` |
| `GET` | `/api/v1/delivery/options` | Returns bound `DeliveryOptions` (`FreeAboveEtb`, `DefaultFeeEtb`) | `200 OK` | `500` |
| `GET` | `/api/v1/menu?category=...&page=1` | Lists menu items (optional `category` filter, `MenuOptions.DefaultPageSize`) | `200 OK` | `400 Bad Request` |
| `GET` | `/api/v1/menu/{id}` | Gets a single menu item by ID | `200 OK` | `404 Not Found` |
| `POST` | `/api/v1/menu` | Creates a menu item and returns a `Location` header | `201 Created` | `400 Bad Request` |

## Run
```bash
dotnet run --project module-04-backend/mini-project/AddisEats.Api/AddisEats.Api.csproj
```
