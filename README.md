# Portfolio API Skeleton

A minimal ASP.NET Core 8 Web API demonstrating a set of backend patterns I use in
production systems, stripped of any real business logic or data model. This is a
skeleton, not a working product — the interesting part is the infrastructure, not
the endpoints.

## Patterns demonstrated

- **Two-tier JWT auth** — separate signing keys for client vs. admin tokens, so a
  leaked client secret can never be used to forge an admin token (`Services/TokenService.cs`).
- **Per-request HMAC signing** — a utility for signing/verifying request payloads
  independently of the bearer token, with constant-time comparison to avoid timing
  side-channels (`Services/HmacSignatureValidator.cs`).
- **Sized in-memory cache** — `IMemoryCache` with a global `SizeLimit`, which means
  every cache write anywhere in the app must declare its own `Size` or it throws at
  runtime. `Controllers/SecureDataController.cs` shows the correct pattern.
- **Fixed-window rate limiting** — a tighter bucket on the auth endpoint than on
  general traffic, since auth is what you'd brute-force.
- **Global exception middleware** — clients always get a clean JSON error; the
  real exception only ever goes to the log.
- **EF Core wired to SQL Server, no schema exposed** — `AppDbContext` has zero
  `DbSet`s on purpose. `HealthController` proves connectivity via
  `Database.CanConnectAsync()` without describing what the database actually holds.
- **Docker Compose with a real lesson baked in** — `stop_grace_period: 60s` on the
  SQL Server service, because the default grace period isn't long enough for a
  clean checkpoint/flush under load, and Compose sends `SIGKILL` the instant it
  expires.

## Running it

```bash
cp .env.example .env   # fill in a SQL password and two JWT keys
cp PortfolioApi/appsettings.Example.json PortfolioApi/appsettings.Development.json
docker compose up -d --build
```

`GET /api/health/database` should return `{ "status": "connected" }` once the
containers are up.

## What's intentionally missing

No domain model, no real endpoints beyond auth/health/cache-demo, no admin UI, no
payment integration. Those exist in the systems this pattern set is drawn from —
this repo is the reusable skeleton around them, not the systems themselves.
