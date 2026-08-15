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

## Architecture

Layered monolith, single ASP.NET Core Web API project — no microservices, no
CQRS, no message bus. That's a deliberate choice: at this scope, extra layers
would add indirection without buying anything.

```
Controllers/   HTTP concerns only — parse request, call a service, shape the
               response. No business logic lives here.
Services/      Stateless logic (token issuing, HMAC signing). Injected via DI,
               scoped/singleton per Program.cs.
Data/          EF Core DbContext — the only layer allowed to know about the
               database. Controllers and Services never touch SQL directly.
```

Request pipeline (`Program.cs`, order matters):

```
request → exception middleware → HTTPS redirect → rate limiter
        → authentication → authorization → controller action → response
```

Exception middleware sits outermost so it catches failures from every layer
inside it, including auth/authorization. Rate limiting sits before auth on
purpose — an unauthenticated flood shouldn't reach the JWT validation code at
all.

Dependency injection throughout (`builder.Services.Add...` in `Program.cs`):
`TokenService` and `AppDbContext` are constructor-injected into controllers,
nothing is instantiated with `new` outside of composition root and tests.

## Running it

```bash
cp .env.example .env   # fill in a SQL password and two JWT keys
cp Api/appsettings.Example.json Api/appsettings.Development.json
docker compose up -d --build
```

`GET /api/health/database` should return `{ "status": "connected" }` once the
containers are up.

## What's intentionally missing

No domain model, no real endpoints beyond auth/health/cache-demo, no admin UI, no
payment integration. Those exist in the systems this pattern set is drawn from —
this repo is the reusable skeleton around them, not the systems themselves.
