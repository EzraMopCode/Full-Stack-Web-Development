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
