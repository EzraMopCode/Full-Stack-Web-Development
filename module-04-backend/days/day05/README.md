# Day 05 (Day 55) — Addis Eats Restaurants Capstone Checkpoint

## Exercise 6: Two Different Empty Cases (`GET /api/v1/restaurants/{id}/menu`)
- **`404 Not Found`** (e.g., `/api/v1/restaurants/999/menu`): the parent restaurant resource itself does not exist.
- **`200 OK` with `[]`** (e.g., `/api/v1/restaurants/13/menu`): the restaurant exists, and its menu collection simply has zero items right now.
