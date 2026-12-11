# Changelog

All notable changes to AutoHandel. Format based on [Keep a Changelog](https://keepachangelog.com/).

## [Unreleased]

### Added
- `Domain/Common`: `Error`, `Result`, `Result<T>` (business failures as values, ADR-006) and `IResultFactory`.
- `Application/Common`: CQRS-lite without MediatR – `ICommandHandler`, `IQueryHandler`, `IDispatcher`
  (a DI scope per call) with decorators Logging → Authorization (pass-through until F8) → Validation
  (FluentValidation); `ListCriteria`, `PagedResult<T>`; ports `IClock`, `ICurrentUser`; `AddApplication()`.
- Packages: FluentValidation 12.2.0, Microsoft.Extensions.DependencyInjection/Logging.Abstractions 10.0.16,
  NSubstitute 6.2.0, AwesomeAssertions 9.6.0 (tests).
- Unit tests for `Result` and `ValidationDecorator` (15 tests).
- `IUnitOfWork` (one save per use case in an explicit transaction) and EF interceptors:
  `SoftDeleteInterceptor` (delete → `IsActive = 0`, new rows active), `TimestampInterceptor` (`CreatedAt`,
  `UpdatedAt` from `IClock`), `AuditInterceptor` (`AuditLog` with operation I/U/D, values before/after as JSON,
  one `CorrelationId` per save).
- `SystemClock` (UTC for the database, Polish business date), `LocalCurrentUser` (stand-in until F8),
  `AddInfrastructure()` registered in `MauiProgram` with `AUTOHANDEL_DB`.
- Serilog file log in `%LocalAppData%\AutoHandel\logi` (daily files, 30 days, Microsoft/EF only from Warning)
  and a startup log line with the version. Packages: Serilog.Extensions.Logging 10.0.0, Serilog.Sinks.File 7.0.0.
- Integration tests (`Category=Integration`) on `AUTOHANDEL_TEST_DB`, recreated from `db/001`, `002`, `101`:
  soft delete with audit, update with audit of changed columns only.
- Architecture tests (TngTech.ArchUnitNET.xUnit 0.13.5): dependency rule for Domain, Application and Presentation
  (Infrastructure only in `MauiProgram`), no EF Core in Domain and Application, `Handler` and `ViewModel` suffixes.
  The MAUI Presentation dll is read from its build output.
- CI: `.github/workflows/ci.yml` on `windows-latest` – format check, Release build, all tests including integration
  tests on LocalDB, test results and coverage as an artifact.

### Changed
- Presentation uses the full name `Microsoft.Maui.Controls.Application`, because `Application` now also
  names the `AutoHandel.Application` namespace.

## [0.1.0] – 2026-12-11 (lab 1)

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
- Presentation shell: `AppShell` with a locked flyout menu (Pulpit, Handel, Serwis, Analizy, Kartoteki,
  Ustawienia) and placeholder pages for all modules; routes in `Navigation/Routes.cs`.
- Design system: colour, spacing, radius and font-size tokens (`Colors.xaml`), implicit and named styles
  (`Styles.xaml`), light and dark theme via `AppThemeBinding`.
- Hand-written MVVM helpers: `ViewModelBase` (`INotifyPropertyChanged`, `SetProperty`, `IsBusy`),
  `RelayCommand`, `AsyncRelayCommand` (blocks double execution, routes errors to `IErrorHandler`).
- Services: `IDialogService`, `INavigationService` (Shell), `IThemeService` (saved in preferences),
  global `IErrorHandler` hooked to unhandled exceptions.
- Settings page with a theme picker (system / light / dark); UI texts in `Resources/Strings/AppResources.resx`.
- `README.md` (description, screenshot, run in 5 steps, architecture), ADR 001–016 in `docs/adr/`.
- Project documentation in `docs/` and Claude Code commands in `.claude/commands/`.
