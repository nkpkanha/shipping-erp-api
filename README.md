# Shipping ERP – Shipment Management API

A small, production-minded **Shipment Management API** for a shipping & logistics ERP,
built with **ASP.NET Core 8 Web API**, **C#**, and **Entity Framework Core (SQL Server)**.

It demonstrates clean separation of concerns, enforced business rules, efficient
database-side querying, consistent error handling, and behaviour-focused automated tests.

---

## Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | **8.0** (see `global.json`) |
| SQL Server | 2019+ (or use the bundled `docker-compose.yml`) |
| EF Core tools *(optional, for migrations)* | `dotnet tool install --global dotnet-ef` |

> Tests run against the **EF Core in-memory provider**, so you can run `dotnet test`
> **without** a SQL Server instance.

---

## Quick start

```bash
# 1. Restore, build, test  (tests use an in-memory DB — no SQL Server needed)
dotnet restore
dotnet build
dotnet test

# 2. Run the API
#    Uses SQL Server LocalDB by default (installed with Visual Studio; no setup).
#    On macOS/Linux, run `docker compose up -d` first and switch the connection string.
dotnet run --project src/ShippingErp.Api
```

The API starts on **http://localhost:5080** with Swagger UI at
**http://localhost:5080/swagger**. On first run it creates the schema and seeds a few
sample shipments (including one delayed and one cancelled) so the endpoints are
immediately explorable.

### Database setup

The connection string lives in `src/ShippingErp.Api/appsettings.json`
(`ConnectionStrings:DefaultConnection`). It defaults to **SQL Server LocalDB**, which ships
with Visual Studio and needs no setup:

```
Server=(localdb)\MSSQLLocalDB;Database=ShippingErp;Trusted_Connection=True;TrustServerCertificate=True;
```

To use the bundled Dockerised SQL Server instead (e.g. on macOS/Linux), run
`docker compose up -d` and set the connection string to:

```
Server=localhost,1433;Database=ShippingErp;User Id=sa;Password=Your_strong_password123;TrustServerCertificate=True;Encrypt=False;
```

Schema creation happens automatically at startup:
- If migration files are present, `Database.Migrate()` is applied.
- Otherwise the schema is created from the model via `EnsureCreated()`.

To generate a proper migration (recommended for real deployments):

```bash
dotnet ef migrations add InitialCreate \
  --project src/ShippingErp.Infrastructure \
  --startup-project src/ShippingErp.Api
dotnet ef database update \
  --project src/ShippingErp.Infrastructure \
  --startup-project src/ShippingErp.Api
```

---

## API endpoints

| Method | Route | Description |
|--------|-------|-------------|
| `POST` | `/api/shipments` | Create a shipment (number auto-generated if omitted) |
| `GET` | `/api/shipments/{id}?includeHistory=true` | Get a shipment by id (+ optional status history) |
| `GET` | `/api/shipments` | Search: filter + sort + paginate (DB-side) |
| `PUT` | `/api/shipments/{id}/status` | Change status (validates workflow, records history) |
| `GET` | `/api/shipments/{id}/history` | Status-change audit trail |
| `GET` | `/api/shipments/summary` | Management summary (totals, by-status, profit, delayed) |

### Search filters (all optional, combinable)

`shipmentNumber`, `customer`, `origin`, `destination`, `mode`, `status`, `branchId`,
`assignedEmployeeId`, `departureFrom`/`departureTo`, `arrivalFrom`/`arrivalTo`.

Paging: `page` (default 1), `pageSize` (default 20, max 100).
Sorting: `sortBy` (whitelisted field) + `sortDescending` (default true).

Ready-to-run samples: **`src/ShippingErp.Api/ShippingErp.Api.http`** and
**`docs/ShippingErp.postman_collection.json`**.

---

## Business rules enforced

- **Shipment number** is unique (DB unique index + service check); auto-generated as `SHP-yyyyMMdd-XXXXXX`.
- **Validation**: mandatory fields, text lengths, non-negative revenue/cost, arrival must be later than departure.
- **Workflow**: `Draft → Booked → InTransit → CustomsClearance → Delivered → Closed`.
  Any **active** status may be **Cancelled**. `Closed` and `Cancelled` are terminal; illegal transitions are rejected.
- **Estimated profit** = revenue − cost (computed, never stored).
- **Delayed** = expected arrival date has passed and status is not Delivered/Closed/Cancelled.
- **Status history** records previous status, new status, timestamp, acting employee, and optional remarks.

---

## Error handling

All failures return **RFC 7807 ProblemDetails** (`application/problem+json`) with correct status codes:

| Situation | Status |
|-----------|--------|
| Validation error | `400` (with per-field `errors`) |
| Not found | `404` |
| Duplicate shipment number | `409` |
| Invalid status transition | `409` |
| Concurrency conflict | `409` |
| Unexpected error | `500` (generic message; full detail logged, never leaked) |

---

## Project structure

```
src/
  ShippingErp.Domain          # Entities, enums, workflow rules, domain exceptions (no deps)
  ShippingErp.Application      # DTOs, validators, services, repository abstractions
  ShippingErp.Infrastructure  # EF Core DbContext, configs, repository, migrations, seeding
  ShippingErp.Api             # Controllers, exception middleware, Swagger, composition root
tests/
  ShippingErp.Tests           # Domain, service, and HTTP integration tests (xUnit)
```

See **`ARCHITECTURE.md`** for the design rationale and leadership answers, and
**`REQUIREMENTS.md`** for the completed/incomplete checklist and AI-tool disclosure.

---

## Running the tests

```bash
dotnet test
```

Coverage includes: valid/invalid status transitions, shipment creation, date validation,
duplicate numbers, not-found handling, the summary & delayed calculation, search
filtering/pagination, and full HTTP round-trips through the real pipeline.
