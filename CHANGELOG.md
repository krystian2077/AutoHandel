# Changelog

All notable changes to AutoHandel. Format based on [Keep a Changelog](https://keepachangelog.com/).

## [Unreleased]

### Added
- Solution `AutoHandel.sln` with 4 projects (Domain, Application, Infrastructure, Presentation – MAUI, Windows only)
  and 4 xUnit test projects; references follow the Clean Architecture dependency rule.
- Shared build settings (`Directory.Build.props`), central package versions (`Directory.Packages.props`),
  `.editorconfig`, `.gitignore`, `global.json` (SDK 10.0.4xx).
- Database scripts `db/001_schema.sql`, `db/002_reference_data.sql` and generator `db/generate_schema.py`.
- `db/003_demo_data.sql`: light demo data (11 vehicles in all 8 statuses, 8 customers, purchases Z2–Z8 with
  real NBP rates, consignment, sales S1/S2, costs, service tasks, photos, price history, reservation). Idempotent.
- `db/101_widen_exchange_rates.sql`: exchange-rate columns `decimal(10,4)` → `decimal(12,6)` (exact JPY rates).
- `db/check_schema.sql`: read-only summary of tables, foreign keys and indexes (33 tables, 46 FKs, 99 indexes).
- EF Core 10.0.16 (SqlServer, Design) in Infrastructure; local tool `dotnet-ef` 10.0.16 (`dotnet-tools.json`).
- `db/scaffold.ps1`: database-first scaffold of 33 entities into `Domain/Entities` and `AutoHandelDbContext`
  into `Infrastructure/Persistence`.
- `AutoHandelDbContext.Partial.cs`: global soft-delete query filters (`IsActive`) for 32 entities.
- Project documentation in `docs/` and Claude Code commands in `.claude/commands/`.
