# Requirements Checklist & Disclosures

## Completed requirements

### 4.1 Create a shipment
- [x] Create endpoint (`POST /api/shipments`)
- [x] Unique shipment number generated (`SHP-yyyyMMdd-XXXXXX`) or validated when supplied
- [x] Mandatory fields and text-length validation (FluentValidation)
- [x] Negative estimated revenue/cost rejected
- [x] Expected arrival required to be later than expected departure
- [x] Initial status (`Draft`) and creation timestamp set

### 4.2 Retrieve and search
- [x] Get by id (`GET /api/shipments/{id}`)
- [x] Estimated profit returned (revenue − cost)
- [x] Searchable list with pagination and sorting
- [x] Far more than four filters (number, customer, origin, destination, mode, status, branch, assigned employee, departure range, arrival range)
- [x] Filtering + pagination applied at the database-query level (`IQueryable`, `AsNoTracking`, `Skip/Take`)

### 4.3 Update status
- [x] Dedicated status-change endpoint (`PUT /api/shipments/{id}/status`)
- [x] Invalid workflow transitions rejected with a meaningful 409 response
- [x] Previous status, new status, timestamp, and acting employee recorded
- [x] Optional remarks stored in history

### 4.4 Management summary
- [x] Summary endpoint (`GET /api/shipments/summary`): total, by-status, total revenue, total cost, total profit, delayed count
- [x] Delayed defined as arrival passed and not Delivered/Closed/Cancelled

### 4.5 Error handling & validation
- [x] Consistent RFC 7807 responses for validation, not-found, duplicate number, invalid transition, and unexpected errors
- [x] Appropriate HTTP status codes
- [x] No stack traces / connection details / sensitive config exposed
- [x] Business validation kept out of controllers (service + domain + validators)

### 4.6 Automated tests
- [x] Successful shipment creation
- [x] Invalid departure/arrival dates
- [x] Invalid status transition
- [x] Summary / delayed-shipment calculation
- [x] Extras: duplicate number, not-found, search filtering/pagination, and HTTP integration tests

### 5 & 6 Documentation
- [x] `ARCHITECTURE.md` (design + 8 leadership answers)
- [x] `README.md` (prerequisites, DB setup, run/test instructions, endpoints, assumptions, limitations)
- [x] Swagger/OpenAPI, `.http` file, and Postman collection
- [x] Database setup instructions (Docker Compose + migration commands)

## Intentionally out of scope (per the brief)

These were explicitly excluded by the assessment's "Scope control" and are addressed as
*production notes* in `ARCHITECTURE.md` rather than implemented:

- Authentication / full user-management module (roles/branch scoping described in §6)
- Message brokers, Redis, full microservices
- Idempotency-key store (the unique shipment-number index already prevents duplicate shipments; the header-based store is described in §4)
- EF migration files are not committed; the app creates the schema at startup and the exact
  commands to generate migrations are in the README.

## AI-tool disclosure

As required by the submission guidelines: this solution was produced **with AI assistance
(Anthropic's Claude)**, used to scaffold the project, draft the implementation, tests and
documentation. All architecture and business-rule decisions, the layering, the workflow model
and the trade-offs reflect the design described in `ARCHITECTURE.md`. No proprietary templates
or copied third-party source were used; dependencies are standard open-source NuGet packages
(EF Core, FluentValidation, Swashbuckle, xUnit, FluentAssertions). Please review and adapt the
disclosure to accurately reflect your own involvement before submitting.
