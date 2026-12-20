# Completeness audit — Day 70

Exists / Wired / Tested are separate questions. Wired means
observed; Tested means Newman would notice. Nothing has been
observed live from the build machine (no dotnet), so Wired is
honestly N across the board until the first live run.

| Capability | Exists | Wired | Tested |
| --- | --- | --- | --- |
| Project structure, DI, health | Y | N | N |
| Routing, constraints, paging | Y | N | Y |
| Validation, Result, error catalogue | Y | N | Y |
| Pipeline, correlation, logging, Swagger | Y | N | N |
| Register/login/refresh/logout | Y | N | Y |
| Roles, policies, handlers, fallback | Y | N | Y |
| HTTPS, CORS, headers, limits, secrets | Y | N | Partial |
| File upload + authorized reads | Y | N | Partial |
| Email/SMS, templates, events, retries | Y | N | N |
| Secured hub, group authorization | Y | N | N |
| AI client, validation, cache, flag | Y | N | N |
| Job queue, worker, scheduled jobs | Y | N | N |

Gaps: live verification of everything (band 1 process gap),
hub/AI/jobs untested by Newman, openapi.json hand-written
Day 60 and stale, api-tests.html not yet a real report.

## Triage
- Must fix today: anything customer-reachable wrong or
  unprotected. Audit found none by reading: FallbackPolicy
  plus explicit AllowAnonymous, handlers on owned objects.
  The live run is the remaining band-1 item and it needs
  EZRA's machine.
- Must fix this week: regenerate openapi.json and the Newman
  report from a live run; wire-check hub and worker.
- Should have a test: hub group join, AI validation, jobs.
- Known and accepted: in-memory stores, one instance (no
  SignalR backplane), queue loss on restart, fake AI/email
  senders in development.
