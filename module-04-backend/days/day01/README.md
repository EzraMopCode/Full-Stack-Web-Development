# Day 01 (Day 51) — HTTP, REST Fundamentals & API Contracts

## Part 1: What Is a Server? (Non-Technical Explanation)

Think of a server as a restaurant kitchen that stays open around the clock, waiting for orders from diners. When you tap a link or open an app on your phone, you are sending a written request across a network—just like a waiter handing a ticket to the kitchen. Inside, the server reads what you asked for, checks its pantry of stored photos, text, and rules, prepares the exact dish you requested, and sends it back to your screen. If something is missing or you are not allowed in the VIP room, it sends back a polite note explaining why instead of the meal.

---

## Part 2: Browser Network Tab Inspection

Three HTTP requests inspected from a browser Network tab (e.g., loading a public API-backed page / GitHub & JSONPlaceholder):

| # | Method | Full Path | Status Code | Request Body? |
|---|--------|-----------|-------------|---------------|
| 1 | `GET` | `/users/octocat` (`api.github.com`) | `200 OK` | No |
| 2 | `GET` | `/posts?userId=1` (`jsonplaceholder.typicode.com`) | `200 OK` | No |
| 3 | `POST` | `/posts` (`jsonplaceholder.typicode.com`) | `201 Created` | Yes (JSON payload) |

---

## Part 3: Request & Response Headers (Request #3: `POST /posts`)

### Request Headers (4)
1. **`Host: jsonplaceholder.typicode.com`** — Identifies the target domain and port the client wants to reach.
2. **`Content-Type: application/json; charset=UTF-8`** — Tells the server the request body is formatted as UTF-8 JSON.
3. **`Content-Length: 65`** — Specifies the exact byte size of the request body so the server knows when it has received the full payload.
4. **`Accept: application/json`** — Informs the server that the client expects a JSON-formatted response.

### Response Headers (4)
1. **`Content-Type: application/json; charset=utf-8`** — Confirms the response body is UTF-8 encoded JSON.
2. **`Location: https://jsonplaceholder.typicode.com/posts/101`** — Points the client to the newly created resource's URL.
3. **`Cache-Control: no-cache`** — Instructs browsers and proxies not to serve a cached copy without revalidating with the server.
4. **`Access-Control-Allow-Origin: *`** — Allows browser JavaScript on any origin to read this response (CORS policy).

---

## Part 4: Hand-Written HTTP Order Request

Creating an order for two portions of menu item `7` at restaurant `14` in Bole, paid by TeleBirr:

```http
POST /api/v1/orders HTTP/1.1
Host: api.addiseats.et
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI0MiJ9.signature
Content-Type: application/json
Accept: application/json

{
  "restaurantId": 14,
  "deliveryZone": "Bole",
  "paymentMethod": "TeleBirr",
  "items": [
    {
      "menuItemId": 7,
      "quantity": 2
    }
  ]
}
```

---

## Part 5: HTTP Status Codes & Justifications

| Case | Scenario | Status Code | Justification |
|------|----------|-------------|---------------|
| (a) | A list of restaurants is returned | `200 OK` | The `GET` request succeeded and the requested collection is returned in the response body. |
| (b) | An order is created | `201 Created` | A new order resource was successfully created on the server. |
| (c) | An order is cancelled and nothing is returned | `204 No Content` | The cancellation succeeded, and there is intentionally no response body to return. |
| (d) | The `qty` field arrives as `"two"` | `400 Bad Request` | The client sent malformed/invalid input (a string where an integer is required). |
| (e) | The auth token has expired | `401 Unauthorized` | The caller is no longer authenticated and must re-authenticate with a valid token. |
| (f) | A courier attempts to edit a menu | `403 Forbidden` | The caller is authenticated, but their role lacks permission to modify menus. |
| (g) | Someone requests order `99999`, which does not exist | `404 Not Found` | No order resource exists at `/api/v1/orders/99999`. |
| (h) | Your code throws an unhandled exception | `500 Internal Server Error` | An unexpected failure occurred on the server while processing a valid request. |
