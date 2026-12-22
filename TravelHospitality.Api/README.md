# Travel & Hospitality Marketplace — Backend

ASP.NET Core (.NET 8) API for the existing frontend
(hotel-listing and property-details pages). In-memory store
for now; database comes later.

## Run
```
dotnet user-secrets set "Jwt:SigningKey" "<32+ random chars>"
dotnet run
```
Swagger: http://localhost:5218/swagger (see launchSettings)

## Roles
Guest (book, review), Host (own listings, confirm bookings),
Admin.

## Hard rule
Overlapping confirmed bookings for one listing return
409 BOOKING_TIME_TAKEN.

Seed logins (development only): guest 0911234567/almaz123,
host 0912345678/host12345.

## Routes
| Method | Path | Who |
| --- | --- | --- |
| GET | /api/v1/health | public |
| GET | /api/v1/listings?city=&maxPrice=&guests= | public |
| GET | /api/v1/listings/{id} | public |
| POST | /api/v1/auth/register, /login | public |
| POST/PATCH/DELETE | /api/v1/listings[/{id}] | Host owner |
| POST | /api/v1/listings/{id}/bookings | logged in |
| GET | /api/v1/bookings/mine | guest |
| PATCH | /api/v1/bookings/{id}/status | guest/host |
| GET/POST | /api/v1/listings/{id}/reviews | public/booked guest |
| POST/GET | /api/v1/listings/{id}/photo | host/public |

## Frontend integration (next improvement)
hotel-listing.html: fetch GET /api/v1/listings and render
cards from the JSON instead of hard-coded hotels.
property-details.html: read ?id= from the URL, fetch
GET /api/v1/listings/{id}, and POST bookings with the token
from login. CORS already allows localhost:5500.

## Known limitations
In-memory store (resets on restart), no payment yet, no
refresh tokens yet, one photo per listing.
