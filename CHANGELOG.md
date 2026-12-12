# Changelog

All notable changes to AutoHandel. Format based on [Keep a Changelog](https://keepachangelog.com/).

## [Unreleased]

### Added
- Lists without foreign keys (step 1.3) on the list engine: branches, customers, purchase sources, service providers,
  cost categories, tax scenarios and company settings (9 lists with brands and countries). Customer list shows the
  display name (company or "last name first name"), a formatted NIP and only a PESEL mask – the query reads
  `Pesel != null`, never the encrypted bytes (ADR-018). NIP search accepts dashes.
- Five list screen states from chapter 21 (`ListState`): loading, data, empty, no results ("Wyczyść filtry") and
  error ("Spróbuj ponownie"); a failed load clears old rows.
- `Domain/Common` code list enums `CountryZone`, `PurchaseSourceType`, `ServiceProviderSpecialization`,
  `TaxScenarioKind` with Polish labels in resources (key `EnumName + MemberName`, helper `DisplayText`);
  enum filters validated by `ListQueryBase.TryGetEnumFilter`.
- Tests: list states, every enum value has a resource label, query tests for customers, service providers and tax
  scenarios; shared `TestDatabaseExtensions` for list query tests.
- List engine (step 1.2): `CollectionViewModel<TItem>` (Template Method; search with a 300 ms delay that cancels the
  previous query, filters, sorting by column, paging, loading and error state), `TableDescriptor<TItem>` (columns
  named by lambdas, filters, page size) and the shared `DataListView` with `FilterBar` and `PagerBar`.
- Application: `IListQuery<TItem>`, `GetListQuery<TItem>` and one generic `GetListHandler<TItem>` for every list.
- Infrastructure: `ListQueryBase<TEntity, TItem>` (projection, search, filters, count, sort white list, page in one
  SQL composition); brand and country lists on it, country list with a customs zone filter.
- Tests: `AutoHandel.Presentation.Tests` for the list engine with linked source files (ADR-025); integration tests
  for search, sorting, unknown sort column, paging, zone filter and query count.
- Brand list (step 1.1): `GetBrandListQuery` → `GetBrandListHandler` → port `IBrandListQuery` → `BrandListQuery`
  (EF projection with `AsNoTracking`, model count as a subquery), `BrandsViewModel` and `BrandsPage` with
  `CollectionView` and an empty state; `AppearingBehavior` loads a list each time its page appears.
- Tests: handler unit test, integration tests for the brand list (archived brand hidden, active model count,
  one SQL query for the whole list).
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
- Menu: Records group gets Branches (`Oddziały`) and Company settings (`Ustawienia firmy`), Settings group gets
  Audit log (`Dziennik zmian`), all on `PlaceholderPage` for now; Records sorted alphabetically in Polish.
- CI: a new push cancels the older run of the same branch (not on `main`), NuGet package cache, coverage table
  in the run summary by ReportGenerator 5.6.3 (local tool in `dotnet-tools.json`).
- `.github/dependabot.yml` (weekly NuGet and GitHub Actions updates, minor and patch grouped) and a pull request
  template with the Definition of Done checklist.

- Docs: build plan v2 (`docs/PLAN-BUDOWY.md`) after lab 1 – P0 clean-up, phases for labs 2–5 covering all 33
  tables, hand-written `[R]` steps, ready Claude Code prompts and lab questions per step, coverage matrix.
- Docs: ADR-017 audit log without personal data, ADR-018 PESEL encryption and blind index, ADR-019 archive instead
  of delete with named query filters, ADR-020 navigation and modal windows, ADR-021 `Customer.CountryCode` without
  FK, ADR-022 generic forms and business commands, ADR-023 Git workflow, ADR-024 lab scope covers all tables.
- Docs: specification PDF version 1.1 (88 pages) – scope of all 33 tables, build plan v2 in chapter 27, requirement
  mapping in chapter 28, ADR 016–024 in chapter 19, archive and audit rules, PESEL encryption, Git workflow, real
  script names and `decimal(12,6)` rates; HTML sources and build script in `docs/spec/`.
- Docs: `docs/PYTANIA-KONTROLNE.md` (control questions) and Claude Code command `/przepytaj` (oral exam practice).

### Changed
- Database scripts: the `db/generate_schema.py` header and a note in `db/101_widen_exchange_rates.sql` say that
  exchange rates are `decimal(12,6)` after script 101 (`001_schema.sql` is released and stays unchanged).
- Docs: `README.md` separates what is ready from what is planned and shows the CI badge; `CLAUDE.md` and
  `docs/DECISIONS.md` updated with the scope and rules settled after lab 1; ADR-010 lab scope superseded by ADR-024.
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
