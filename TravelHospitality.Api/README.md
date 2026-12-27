# Travel & Hospitality Marketplace — Backend API

ASP.NET Core (.NET 8) backend for the Travel & Hospitality
Marketplace frontend (hotel-listing and property-details pages).
Guests search listings and book stays; hosts manage their own
listings and confirm bookings; reviews come only from guests
who actually booked.

**Status: first complete version (v1).** Data lives in an
in-memory store and resets when the app restarts. Database,
payment, and notifications are future work (see Known
Limitations). This is not yet production-complete.

Verified 2026-12-23 on the developer PC (SDKs 10.0.403 /
11.0.100, project targets net8.0): `dotnet build` succeeded
and Swagger opened at http://localhost:5218/swagger. The full
endpoint flow test (health, listings, guest booking, host
confirm, 409 overlap) is the next verification step.

## Quick Start: Fresh Clone Setup

Prerequisite: .NET 8 SDK (`dotnet --version` shows 8.x).

```powershell
git clone https://github.com/EzraMopCode/Travel-Hospitality-Marketplace.git
cd Travel-Hospitality-Marketplace\backend\TravelHospitality.Api
dotnet user-secrets set "Jwt:SigningKey" "<your-own-32+-character-random-key>"
dotnet run
```

Then open Swagger: http://localhost:5218/swagger

The app refuses to start without a `Jwt:SigningKey` of at
least 32 characters. The key is read from user-secrets in
development — never commit a real key to `appsettings.json`
or to this README.

## Configuration

| Setting | Where | Purpose |
| --- | --- | --- |
| `Jwt:SigningKey` | user-secrets (dev) / environment (prod) | Signs JWT login tokens. 32+ chars, secret. |
| `Jwt:Issuer` | `appsettings.json` | `travel-hospitality-api` |
| `Jwt:Audience` | `appsettings.json` | `travel-hospitality-clients` |
| `Cors:AllowedOrigins` | `appsettings.json` | Frontend origins allowed to call the API (`http://localhost:5500`, `http://127.0.0.1:5500`) |

## Test Logins (development seed data only)

| Role | Phone | Password | Purpose |
| --- | --- | --- | --- |
| Guest | 0911234567 | almaz123 | Search, book, review after booking |
| Host | 0912345678 | host12345 | Own listings, confirm bookings, upload photo |

Seed listings: Sheraton Addis, Kuriftu, Haile Resort,
Bole Guest House. These accounts exist only in the in-memory
seed store; remove them before any real deployment.

## How to Test in Swagger (in order)

1. `GET /api/v1/health` → Healthy.
2. `GET /api/v1/listings` → the 4 seed listings. Try filters:
   `?city=Addis&maxPrice=5000&guests=2`.
3. `POST /api/v1/auth/login` as guest → copy the token.
4. Click **Authorize** in Swagger, paste the token.
5. `POST /api/v1/listings/1/bookings` with check-in/check-out
   dates → 201 Created.
6. Login as host, Authorize with the host token,
   `PATCH /api/v1/bookings/{id}/status` → Confirmed.
7. Book the same listing for overlapping dates again →
   **409 BOOKING_TIME_TAKEN**. This is the hard rule: one
   listing cannot have two overlapping confirmed bookings.

## Routes

| Method | Path | Who |
| --- | --- | --- |
| GET | /api/v1/health | public |
| GET | /api/v1/listings?city=&maxPrice=&guests= | public |
| GET | /api/v1/listings/{id} | public |
| POST | /api/v1/auth/register | public |
| POST | /api/v1/auth/login | public |
| POST | /api/v1/listings | Host/Admin |
| PATCH | /api/v1/listings/{id} | Host owner/Admin |
| DELETE | /api/v1/listings/{id} | Host owner/Admin |
| POST | /api/v1/listings/{listingId}/bookings | logged in |
| GET | /api/v1/bookings/mine | logged in |
| PATCH | /api/v1/bookings/{id}/status | booking guest / listing host / Admin |
| GET | /api/v1/listings/{listingId}/reviews | public |
| POST | /api/v1/listings/{listingId}/reviews | guest with a booking |
| POST | /api/v1/listings/{listingId}/photo | Host owner/Admin |
| GET | /api/v1/listings/{listingId}/photo | public |

## Security Rules (what stops each attack)

- **Write without login:** listing create/update/delete,
  booking, review, and photo upload carry `[Authorize]`
  (role-restricted where shown above). No token → 401.
- **Touching another host's listing:** update, delete, and
  photo upload check `listing.HostId` against the caller's
  user id (Admin excepted) → 403 for non-owners.
- **Touching another guest's booking:** status changes check
  that the caller is the booking guest, the listing host, or
  Admin → 403 otherwise.
- **Fake reviews:** posting a review requires an existing
  booking by that guest for that listing, otherwise
  403 `REVIEW_NEEDS_BOOKING`.
- **Double booking:** overlapping confirmed bookings for one
  listing return 409 `BOOKING_TIME_TAKEN`.
- **Passwords** are hashed (ASP.NET Core Identity hasher),
  never stored or returned in plain text. Login returns a
  JWT; Swagger's Authorize button sends it as a Bearer token.

## Project Structure

```
backend/TravelHospitality.Api/
  Program.cs            App setup: JWT auth, CORS, Swagger
  Controllers/          Health, Listings, Auth, Bookings,
                        Reviews, Photos
  Services/             Store (in-memory seed data),
                        AuthService, ListingService,
                        BookingService (overlap rule)
  Models/               Entities and request/response DTOs
  appsettings.json      Issuer/audience/CORS (no secrets)
  TravelHospitality.Api.http   Ready-made test requests
```

## Frontend Integration (next step)

- `hotel-listing.html`: fetch `GET /api/v1/listings` and
  render cards from the JSON instead of hard-coded hotels.
- `property-details.html`: read `?id=` from the URL, fetch
  `GET /api/v1/listings/{id}`, and POST bookings with the
  token from login.
- CORS already allows `http://localhost:5500` (Live Server).
  Add the real frontend origin before deployment.

## Known Limitations / Future Work

- In-memory store: all data resets on restart. Next:
  EF Core + SQL database.
- No payment yet (TeleBirr/CBE later).
- No email/SMS notifications yet.
- No refresh tokens; JWT expiry means logging in again.
- One photo per listing.
- Seed logins are development-only and must be removed
  before deployment.

## Commit History (backend)

Built in separate commits, one step each: scaffold + health,
listings search/details, JWT auth with roles, host listing
CRUD, bookings with overlap protection, reviews from booked
guests, photo upload, routes/integration notes, user-id claim
+ Swagger Authorize fix, and this README.

## IBT Module 4 placement

This backend lives in the IBT repository under
`module-04-backend/travel-hospitality-backend/`
(backend only). The university IP front end is a separate
group project and does not need this API to run.

New endpoints (2026-12-27): `GET /auth/me`,
`POST /auth/change-password`, listing filters `minPrice`,
`area`, `q`, `GET /listings/cities`, `GET /listings/mine`,
`GET /listings/{id}/estimate`,
`GET /listings/{id}/availability`, `GET /bookings/host`,
`GET /bookings` (admin), `GET /bookings/{id}`,
favorites `GET/POST/DELETE /favorites`, and
`DELETE /listings/{id}/reviews/{reviewId}`.
