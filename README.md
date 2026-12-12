# AutoHandel

[![CI](https://github.com/krystian2077/AutoHandel/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/krystian2077/AutoHandel/actions/workflows/ci.yml)

Desktop ERP for a used-car dealer and consignment lot that imports cars from Germany, Switzerland, Japan,
the USA and other countries. It tracks a car from the first offer through purchase, import taxes (duty,
excise, import VAT, PCC), preparation and service costs, to the sale and its margin.

Built with .NET 10 and .NET MAUI (Windows) on Clean Architecture. University project for the PDAB course
(WSB, year 3) and a portfolio project. The UI is in Polish; code and documentation are in English.

![Main window with the navigation menu](docs/images/shell.png)

## Status

| Stage | Tag | Scope | State |
|---|---|---|---|
| Lab 1 | `lab1` | database (33 tables, demo data), EF Core scaffold, application shell with all modules, light/dark theme | done |
| Lab 2 | – | lists of the 9 tables without FK with filtering, sorting and paging, KPI dashboard | planned |
| Lab 3 | – | forms of the 9 tables without FK, lists of all 24 tables with FK | planned |
| Lab 4 | – | forms with FK chosen in modal windows, vehicle state machine, purchase and sale, business views | planned |
| Lab 5 | – | NBP exchange rates, PDF and Excel export, charts, release 0.5.0 | planned |

What exists today (foundations for the stages above):

| Area | Ready | Planned |
|---|---|---|
| Database | 33 tables, 46 FKs, reference and demo data, scripts tested on SQL Server 2025 and Express | PESEL hash column (`db/102`) |
| Domain | scaffolded entities, `Result` / `Error` | `Money` and other value objects, tax scenarios Z1–Z9 / S1–S5, vehicle state machine |
| Application | CQRS-lite dispatcher with logging, authorization and validation decorators, ports `IClock`, `ICurrentUser` | use cases per module |
| Infrastructure | EF Core 10 database-first, unit of work, soft-delete / timestamp / audit interceptors, Serilog file log | adapters for NBP, GUS, VIES, KSeF; PDF and Excel documents |
| Presentation | Shell with the full menu, hand-written MVVM helpers, design tokens, light and dark theme | lists, forms, modal windows, reports |
| Quality | unit, integration and architecture tests, CI on GitHub Actions | query-count and load tests, mutation testing |

The full plan, step by step, is in [docs/PLAN-BUDOWY.md](docs/PLAN-BUDOWY.md) (Polish). Changes are listed in
[CHANGELOG.md](CHANGELOG.md).

## Run in 5 steps

Requirements: Windows 10 (19041) or later, [.NET 10 SDK](https://dotnet.microsoft.com/download) with the MAUI
workload, SQL Server 2022+ (Express is enough), `sqlcmd`.

1. **Clone** the repository.

   ```powershell
   git clone https://github.com/krystian2077/AutoHandel.git
   cd AutoHandel
   ```

2. **Create the database.** The scripts are idempotent; run them in this order.

   ```powershell
   foreach ($s in '001_schema','002_reference_data','101_widen_exchange_rates','003_demo_data') {
       sqlcmd -S localhost -E -C -b -i "db/$s.sql"
   }
   ```

3. **Set the connection string** as a user environment variable (Windows authentication, no password).

   ```powershell
   [Environment]::SetEnvironmentVariable('AUTOHANDEL_DB',
       'Server=localhost;Database=AutoHandel;Trusted_Connection=True;TrustServerCertificate=True', 'User')
   ```

4. **Build and test.** Warnings are treated as errors.

   ```powershell
   dotnet workload install maui
   dotnet build AutoHandel.sln
   dotnet test AutoHandel.sln
   ```

5. **Run** the application.

   ```powershell
   dotnet build src/AutoHandel.Presentation -t:Run -f net10.0-windows10.0.19041.0
   ```

## Architecture in brief

```
Presentation (MAUI, MVVM) ──► Application (use cases, ports) ──► Domain (entities, tax rules)
Infrastructure (EF Core, integrations) ──► Application ──► Domain
```

- **Domain** – entities scaffolded from the database (`partial`, behaviour goes to `*.Behavior.cs`) and the
  `Result` type for business failures. Planned: value objects such as `Money`, tax scenarios Z1–Z9 / S1–S5 as
  strategies, the vehicle state machine. No NuGet packages.
- **Application** – commands and queries with their handlers (CQRS-lite without MediatR) behind a dispatcher with
  logging, authorization and validation decorators; ports such as `IClock` and `ICurrentUser`.
- **Infrastructure** – EF Core 10 database-first `DbContext` with soft-delete query filters, unit of work and
  interceptors for timestamps, soft delete and the audit log. Planned: adapters for NBP, GUS, VIES and KSeF.
- **Presentation** – .NET MAUI Shell, hand-written MVVM (`ViewModelBase`, `RelayCommand`,
  `AsyncRelayCommand`), design tokens for light and dark theme. References Infrastructure only in
  `MauiProgram.cs` (composition root).

The dependency rule is enforced by architecture tests (ArchUnitNET) on every build in CI.

The database (`db/`) is the source of truth: schema changes are new SQL scripts followed by
`db/scaffold.ps1`, never EF migrations. Key decisions are recorded as [ADRs](docs/adr/README.md).

## Tech stack

.NET 10 LTS · C# 14 · .NET MAUI · EF Core 10 · SQL Server · FluentValidation · Serilog · xUnit · NSubstitute ·
AwesomeAssertions · ArchUnitNET · GitHub Actions

## Documentation

- [docs/adr](docs/adr/README.md) – architecture decision records
- [docs/NAMING.md](docs/NAMING.md) – Polish specification names → English identifiers
- [docs/DECISIONS.md](docs/DECISIONS.md) – settled decisions and open items
- [docs/PLAN-BUDOWY.md](docs/PLAN-BUDOWY.md) – build plan with ready prompts per step (Polish)
- [docs/PYTANIA-KONTROLNE.md](docs/PYTANIA-KONTROLNE.md) – control questions for the labs (Polish)
- [docs/AutoHandel-dokumentacja.pdf](docs/AutoHandel-dokumentacja.pdf) – full specification (Polish)

## Workflow

`main` is protected: every change goes through a pull request with green CI and is squash-merged
([ADR-023](docs/adr/0023-git-workflow.md)). Each lab stage is tagged (`lab1` … `lab5`).
