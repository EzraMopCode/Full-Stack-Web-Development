# Addis Eats — REST API Endpoint Design (`/api/v1`)

A contract-first endpoint table for the **Addis Eats** backend API covering **authentication**, **restaurants**, **menus**, **orders**, and **payments**.

## Endpoint Table

| # | Method | Path | Purpose | Success Status | Likely Failure Status |
|---|--------|------|---------|----------------|-----------------------|
| 1 | `POST` | `/api/v1/users` | Register a new customer, restaurant owner, or courier account. | `201 Created` | `409 Conflict` |
| 2 | `POST` | `/api/v1/sessions` | Authenticate user credentials and issue an access token. | `201 Created` | `401 Unauthorized` |
| 3 | `DELETE` | `/api/v1/sessions/current` | Revoke the caller's active session token. | `204 No Content` | `401 Unauthorized` |
| 4 | `GET` | `/api/v1/restaurants?zone=Bole&cuisine=Ethiopian` | List restaurants with optional delivery-zone and cuisine filters. | `200 OK` | `400 Bad Request` |
| 5 | `GET` | `/api/v1/restaurants/{restaurantId}` | Retrieve details for a single restaurant by ID. | `200 OK` | `404 Not Found` |
| 6 | `POST` | `/api/v1/restaurants` | Create a new restaurant profile (owner/admin only). | `201 Created` | `403 Forbidden` |
| 7 | `PATCH` | `/api/v1/restaurants/{restaurantId}` | Update restaurant details such as opening hours or delivery zones. | `200 OK` | `403 Forbidden` |
| 8 | `GET` | `/api/v1/restaurants/{restaurantId}/menu-items?category=Main` | List menu items for a restaurant, optionally filtered by category. | `200 OK` | `404 Not Found` |
| 9 | `POST` | `/api/v1/restaurants/{restaurantId}/menu-items` | Add a new dish to a restaurant's menu. | `201 Created` | `400 Bad Request` |
| 10 | `PATCH` | `/api/v1/restaurants/{restaurantId}/menu-items/{menuItemId}` | Update price, availability, or description of a menu item. | `200 OK` | `403 Forbidden` |
| 11 | `DELETE` | `/api/v1/restaurants/{restaurantId}/menu-items/{menuItemId}` | Remove a discontinued dish from a restaurant's menu. | `204 No Content` | `404 Not Found` |
| 12 | `POST` | `/api/v1/orders` | Place a new food order with line items and delivery zone. | `201 Created` | `400 Bad Request` |
| 13 | `GET` | `/api/v1/orders?status=pending` | List the authenticated user's orders, optionally filtered by status. | `200 OK` | `401 Unauthorized` |
| 14 | `GET` | `/api/v1/orders/{orderId}` | Retrieve full details and current status of a specific order. | `200 OK` | `404 Not Found` |
| 15 | `PATCH` | `/api/v1/orders/{orderId}` | Update an order's lifecycle status (e.g., confirmed, picked-up, cancelled). | `200 OK` | `409 Conflict` |
| 16 | `POST` | `/api/v1/orders/{orderId}/payments` | Initiate a payment (e.g., TeleBirr) for a specific order. | `201 Created` | `402 Payment Required` |
| 17 | `GET` | `/api/v1/orders/{orderId}/payments/{paymentId}` | Check the settlement status and receipt of an order payment. | `200 OK` | `404 Not Found` |

## Contract Self-Check
- **No verbs in paths**: All routes use nouns (`users`, `sessions`, `restaurants`, `menu-items`, `orders`, `payments`); actions are expressed via HTTP methods (`GET`, `POST`, `PATCH`, `DELETE`).
- **Plural collections**: Every collection segment is plural.
- **Identifiers in path, filters in query string**: Resource IDs use `{id}` path parameters; filtering uses `?zone=...`, `?cuisine=...`, `?category=...`, `?status=...`.
- **Versioned**: All routes live under `/api/v1`.
- **Accurate status codes**: Every creation returns `201 Created`, empty deletions return `204 No Content`, and client errors use `4xx` codes (`400`, `401`, `402`, `403`, `404`, `409`).
