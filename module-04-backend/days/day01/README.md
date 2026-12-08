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
