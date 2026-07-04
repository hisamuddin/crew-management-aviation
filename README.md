# AeroOps Control Plane

Large-scale aviation operations simulation built as a modular monolith with event-driven integration seams. The repository contains a .NET 7 API, React/TypeScript operations console, SQL Server, Redis, Kafka, Prometheus, Grafana, and an API gateway.

## Architecture

```text
React/MUI -> YARP Gateway -> AeroOps API -> SQL Server
                              |    |------> Redis (pass validation)
                              |-----------> Kafka (domain events)
Prometheus <- /metrics <- API               -> consumers / integrations
```

The API is split by business capability (`Auth`, `Transport`, `Passes`, `Hotels`, `Flights`, `Vendors`, `Compliance`). Airport and region are first-class tenant keys on operational records, enabling SQL partitioning and regional deployment later without changing API contracts.

## Quick start

1. Copy `.env.example` to `.env` and change all secrets.
2. Run `docker compose up --build`.
3. Open the console at `http://localhost:3000`, API docs at `http://localhost:8080/swagger`, Prometheus at `http://localhost:9090`, and Grafana at `http://localhost:3001`.

Seed users all use `ChangeMe123!`: `admin@aeroops.local`, `crew@aeroops.local`, `vendor@aeroops.local`, `security@aeroops.local`, `regulator@aeroops.local`. Seed accounts are development-only.

## Local development

```powershell
dotnet restore AeroOps.sln
dotnet run --project src/AeroOps.Api
cd src/aeroops-web
npm install
npm run dev
```

## Production notes

- Move JWT and database secrets to a vault; rotate signing keys.
- Replace `EnsureCreated` with reviewed EF migrations.
- Configure SQL partition functions/schemes using `infrastructure/sql/partitioning.sql`.
- Use managed Kafka/Redis/SQL, TLS, WAF, autoscaling, and multiple API replicas.
- Biometric endpoints accept a provider verification token, never raw biometric templates.

