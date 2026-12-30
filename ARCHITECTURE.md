# Architecture & Leadership Note

## 1. Solution structure and where business logic lives

The solution uses a **pragmatic Clean/Onion architecture** with four projects plus tests:

- **Domain** – entities (`Shipment`, `ShipmentStatusHistory`), enums, the status machine
  (`ShipmentWorkflow`), and domain exceptions. No external dependencies.
- **Application** – use-case services (`ShipmentService`), DTOs, FluentValidation validators,
  and **abstractions** (`IShipmentRepository`, `IDateTimeProvider`). Persistence-ignorant.
- **Infrastructure** – EF Core `DbContext`, entity configurations, the repository
  implementation, migrations, and seeding. The only project that references EF Core.
- **Api** – controllers, the global exception-to-ProblemDetails middleware, Swagger, DI.

**Business logic lives in two complementary places.** Invariants that must *always* hold
live on the **domain aggregate** — `Shipment.Create` and `Shipment.ChangeStatus` enforce
valid dates, non-negative amounts, legal status transitions and audit-history creation, so a
`Shipment` object can never be constructed or mutated into an illegal state. **Orchestration**
(validation, uniqueness checks, loading/saving, mapping) lives in the **application service**.
Controllers stay thin: they bind input and delegate. Dependencies point **inward** (Api →
Application → Domain; Infrastructure implements Application interfaces), which keeps the core
testable and swappable.

## 2. Modular monolith vs microservices

**Start as a modular monolith.** For a single team building an ERP whose module boundaries
(CRM, quotations, shipments, billing, payments…) are still being discovered, a monolith gives
atomic transactions, one deployable, simple local debugging, and cheap refactoring of
boundaries — at a fraction of the operational cost. The code is already organised by module
(folders/projects per bounded context) with communication through interfaces, so a module can
later be extracted with minimal churn.

**Triggers to extract a service:** a module needs **independent scaling** (e.g. document
generation or reporting load swamping operational transactions); **independent deploy cadence**
or a separate team owning it; divergent **availability/compliance** needs (payments/PCI); or a
genuine polyglot persistence need. Extract one module at a time, behind a stable contract —
never a big-bang rewrite.

## 3. Consistency across shipment, billing and payment modules

Within the monolith, a single operation spanning modules runs in **one database transaction** —
strong consistency, no distributed-transaction machinery.

Across **asynchronous or eventually-separated** boundaries, use the **outbox pattern**: the
business change and an integration event are written in the same local transaction, then a
relay publishes the event; consumers are **idempotent** and handlers are **retried** safely.
Multi-step business flows (shipment delivered → invoice raised → payment captured) are modelled
as **sagas** with explicit **compensating actions** (e.g. void an invoice if a later step
fails) rather than two-phase commit. Money values use `decimal(18,2)` and are never recomputed
from floating point.

## 4. Duplicate requests and concurrent updates

- **Duplicate creates:** a **unique index** on `ShipmentNumber` is the hard guarantee; the
  service also pre-checks. For client retries, the API should honour an **`Idempotency-Key`**
  header — persist the key with the first result and replay it on repeats (noted as a
  production add; the unique constraint already prevents duplicate shipments today).
- **Concurrent edits:** the `Shipment` carries a **`rowversion` concurrency token**. If two
  users load and then save the same shipment, the second save fails the optimistic-concurrency
  check and the API returns **409 Conflict**, prompting a reload — no silent lost updates.
  Status changes additionally go through the workflow guard, so conflicting transitions are
  rejected on business grounds too.

## 5. Scaling to millions of records and large reports

- **Query at the database, never in memory.** All filtering, sorting and paging run as a single
  translated SQL query (`IQueryable` + `Skip/Take`); reads use `AsNoTracking`. Sorting is
  restricted to a **whitelist** with a stable id tiebreaker for deterministic paging.
- **Indexing** targets the real access paths: unique `ShipmentNumber`, and indexes on `Status`,
  `BranchId`, `AssignedEmployeeId`, `ExpectedArrivalDate`, plus composites
  `(Status, ExpectedArrivalDate)` and `(BranchId, Status)`.
- **Keyset pagination** replaces large offsets once pages get deep.
- **Separate reporting from operations.** Heavy management reports should run against a **read
  replica** or a **pre-aggregated/materialised** store (nightly or near-real-time via the
  outbox events), and be **cached** with sensible TTLs — so analytics never contend with
  operational transactions. Partitioning/archival of closed shipments keeps the hot table small.

## 6. Branch access, roles, audit, secrets, logging, monitoring

- **Branch-level access:** every query is scoped by the caller's permitted `BranchId`(s) via a
  global/row-level filter, enforced centrally so no endpoint can forget it.
- **Roles:** JWT/OIDC auth with role/claim-based authorization policies (e.g. operator vs
  manager vs admin) applied at the endpoint and data-scope level.
- **Audit:** status changes are already recorded; broadened to a general audit trail
  (who/what/when/before/after) via EF `SaveChanges` interceptors for sensitive entities.
- **Secrets:** never in source. Environment variables / **Azure Key Vault** (or AWS Secrets
  Manager), injected through configuration; connection strings and keys rotated.
- **Logging:** structured logging (Serilog) with correlation ids; no PII, stack traces or
  connection details in responses (already enforced by the exception middleware).
- **Monitoring:** health checks, **OpenTelemetry** traces/metrics, dashboards and alerts on
  error rate, latency, and queue depth; centralised log aggregation.

## 7. Organising and leading a team across modules

Assign **clear module ownership** (a small owning group per bounded context) while keeping
**shared standards** across the codebase. Keep contracts between modules explicit and reviewed.
Run lightweight ceremonies (planning, stand-ups, retros), maintain an **architecture decision
record (ADR)** log for significant choices, and pair/rotate people across modules to avoid silos
and bus-factor risk. Protect a slice of each iteration for reliability and tech-debt work. Lead
by setting the "definition of done" (tested, documented, observable) and reviewing for design,
not just correctness.

## 8. Coding standards, PR practice, testing, tech-debt

- **Standards:** enforced automatically — `.editorconfig`, analyzers, and `dotnet format` in CI;
  nullable reference types on; consistent naming and async conventions.
- **Pull requests:** small and focused, green CI required (build + tests + lint), at least one
  reviewer, PR template with context and testing notes; trunk-based with short-lived branches.
- **Testing expectations:** behaviour-focused unit tests for domain/service logic, integration
  tests through the real HTTP pipeline (as included here), meaningful coverage of business rules
  rather than a coverage-percentage target; the build fails on failing tests.
- **Technical debt:** tracked in the backlog, labelled and triaged; a standing reliability
  budget each iteration; ADRs to prevent re-litigating decisions; the "boy-scout rule" for
  incidental cleanup. Refactor boundaries early while they are still cheap to move.
