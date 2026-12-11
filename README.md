# AutoHandel

Desktop ERP for a used-car dealer and consignment lot that imports cars from Germany, Switzerland, Japan,
the USA and other countries. It tracks a car from the first offer through purchase, import taxes (duty,
excise, import VAT, PCC), preparation and service costs, to the sale and its margin.

Built with .NET 10 and .NET MAUI (Windows) on Clean Architecture. University project for the PDAB course
(WSB, year 3) and a portfolio project. The UI is in Polish; code and documentation are in English.

![Main window with the navigation menu](docs/images/shell.png)

## Status

| Stage | Tag | Scope |
|---|---|---|
| Lab 1 | `lab1` | database (33 tables, demo data), EF Core scaffold, application shell with all modules, light/dark theme |
| Lab 2–5 | – | records, lists and forms, purchase and sale, tax scenarios, reports |

Changes are listed in [CHANGELOG.md](CHANGELOG.md).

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

- **Domain** – entities scaffolded from the database (`partial`, behaviour in `*.Behavior.cs`), value objects
  such as `Money`, tax scenarios Z1–Z9 / S1–S5 as strategies, the vehicle state machine. No NuGet packages.
- **Application** – commands and queries with their handlers (CQRS-lite without MediatR), validation, and ports
  such as `IExchangeRateProvider`.
- **Infrastructure** – EF Core 10 database-first `DbContext` with soft-delete filters, adapters for NBP, GUS,
  VIES, KSeF and others.
- **Presentation** – .NET MAUI Shell, hand-written MVVM (`ViewModelBase`, `RelayCommand`,
  `AsyncRelayCommand`), design tokens for light and dark theme. References Infrastructure only in
  `MauiProgram.cs` (composition root).

The database (`db/`) is the source of truth: schema changes are new SQL scripts followed by
`db/scaffold.ps1`, never EF migrations. Key decisions are recorded as [ADRs](docs/adr/README.md).

## Tech stack

.NET 10 LTS · C# · .NET MAUI · EF Core 10 · SQL Server · xUnit · NSubstitute · ArchUnitNET

## Documentation

- [docs/adr](docs/adr/README.md) – architecture decision records
- [docs/NAMING.md](docs/NAMING.md) – Polish specification names → English identifiers
- [docs/DECISIONS.md](docs/DECISIONS.md) – settled decisions and open items
- [docs/PLAN-BUDOWY.md](docs/PLAN-BUDOWY.md) – build plan (Polish)
