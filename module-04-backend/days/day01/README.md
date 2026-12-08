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

---

## Part 6: Public API Contract Analysis (`GitHub REST API`)

Public API chosen: **GitHub REST API** (`https://api.github.com`)

### Three Things Its Contract Promises
1. **Consistent JSON response & error shape**: Endpoints return UTF-8 JSON objects, and errors include a clear `message` field alongside standard HTTP status codes (`401`, `403`, `404`, `422`).
2. **Explicit rate-limiting headers**: Every response includes `X-RateLimit-Limit`, `X-RateLimit-Remaining`, and `X-RateLimit-Reset` so clients can throttle or back off safely.
3. **Pagination via `Link` headers**: List endpoints accept `per_page` and `page` query parameters and provide `next`/`prev`/`last` URLs in the `Link` response header.

### One Undocumented Detail Worth Knowing Before Depending on It
- **Exact latency & cold-start/degradation behavior under partial outages**: While rate limits are documented, the contract does not specify p95/p99 response-time SLAs or how quickly `X-RateLimit` counters recover during secondary (abuse) rate-limit triggers—meaning production callers still need timeouts, retries with jitter, and circuit breakers.

---

## Mini-Project
See the Addis Eats API endpoint contract in [`endpoints.md`](../../mini-project/endpoints.md).
