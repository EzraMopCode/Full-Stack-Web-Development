# AddisEats.Api

Day 54 — Framework Foundations. One project that grows day to day.

Run it:

```bash
dotnet run
```

Swagger URL: http://localhost:5217/swagger

## Day 54

### Exercise 1 — Scaffold
Scaffolded as a controllers Web API (`dotnet new webapi --use-controllers`),
weather sample deleted. Swagger loads at the URL above in Development.

### Exercise 2 — Health endpoint
`GET /api/v1/health` returns 200 with the current UTC time and the
environment name.
