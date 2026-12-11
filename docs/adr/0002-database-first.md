# ADR-002: Database-first with entities scaffolded into Domain

Status: accepted (10.12.2026)

## Context

The lecture uses database-first (SSMS/DataGrip, `dotnet ef dbcontext scaffold`). The database is the source of truth.

## Decision

Write the schema as SQL scripts in `db/` and scaffold entities into `Domain/Entities` with `db/scaffold.ps1`. No EF migrations. Schema changes only through new `db/1xx_*.sql` scripts.

## Consequences

- **Pro:** matches the labs
- **Pro:** entities are `partial`; behaviour lives in `*.Behavior.cs`, EF configuration in `AutoHandelDbContext.Partial.cs`, so a new scaffold destroys nothing
- **Con:** scaffolded files must never be edited by hand

Related: ADR-016 (file suffix `*.Behavior.cs` instead of `*.Zachowanie.cs` from the PDF).
