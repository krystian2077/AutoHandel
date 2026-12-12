# AutoHandel – instructions for Claude Code

AutoHandel is a Windows desktop ERP for a used-car dealer / consignment lot that imports cars (DE, CH, JP, USA and more).
It is a university project (course PDAB, WSB, year 3) and a portfolio project. Author: Krystian.

- Full specification: `docs/AutoHandel-dokumentacja.pdf` (Polish, 88 pages, version 1.1; HTML sources in
  `docs/spec/`). It uses **Polish identifiers**; the code uses **English** ones – translate with `docs/NAMING.md`.
- Step-by-step plan with ready prompts: `docs/PLAN-BUDOWY.md` (v2, after lab 1). Decisions and open items:
  `docs/DECISIONS.md`. Control questions: `docs/PYTANIA-KONTROLNE.md`.
- If something is unclear, the PDF decides. If the PDF is silent, ask instead of guessing.
- **Talk to Krystian in Polish.** Code, identifiers, comments, commit messages: English. UI texts: Polish, in
  `Resources/Strings/AppResources.resx` (never hard-coded in XAML or C#).

## Golden rules

1. **Dependency rule (Clean Architecture).** Dependencies point inwards only:
   `Presentation → Application → Domain`, `Infrastructure → Application → Domain`.
   Presentation references Infrastructure **only in `MauiProgram.cs`** (DI registration).
   Domain knows nothing about EF Core, MAUI, HttpClient or any NuGet package beyond the BCL.
2. **Krystian must understand every line.** The lecturer asks oral questions about the code. Write plain code,
   no clever tricks. After each step explain in Polish: what was built, why, which lab question may come and how to answer.
3. **Steps marked [R] in the plan are written by Krystian himself** (the first list, form, modal and report of each
   kind). In those steps do not write the code: explain, review, ask questions, point to the lecture example.
   **Syllabus mechanisms are hand-written:** `RelayCommand`, `AsyncRelayCommand`, `ViewModelBase`
   (`INotifyPropertyChanged`), view-model validation (`INotifyDataErrorInfo`). CommunityToolkit.Mvvm only after the
   labs and only with explicit consent.
4. **Small steps.** One plan step at a time. After a step: build with no warnings, tests green, propose a
   Conventional Commit. Do not start the next step unless asked.
5. **Never edit scaffolded files** (`src/AutoHandel.Domain/Entities/*.cs` without a suffix, `AutoHandelDbContext.cs`).
   Entity behaviour goes to `Xxx.Behavior.cs` (partial), EF configuration to `AutoHandelDbContext.Partial.cs`
   (`OnModelCreatingPartial`).
6. **Schema changes only via a new script** `db/1xx_description.sql`, then `db/scaffold.ps1`. Never edit released
   scripts `001–004`. No EF migrations (database-first, as in the lecture).
7. Out of scope: leasing and credit. No secrets in the repo.
8. **No personal data in logs or in `AuditLog`** (ADR-017): a new column with personal data goes to `SensitiveColumns`.
   PESEL only encrypted through `IPersonalDataProtector`, searched by `PeselHash`, masked in the UI (ADR-018).

## Stack

- .NET 10 LTS, C# 14, .NET MAUI (Windows only: `net10.0-windows10.0.19041.0`), EF Core 10 + SqlServer.
- SQL Server 2025 Developer, default instance (`localhost`), Windows auth. Use only features that Express also has.
  Connection string in the user environment variable `AUTOHANDEL_DB`.
- UI: CommunityToolkit.Maui 16.x, Syncfusion .NET MAUI 35.x (Community licence; until the key exists use plain
  MAUI controls), LiveCharts2 as fallback.
- Application: FluentValidation. Infrastructure: Microsoft.Extensions.Http.Resilience, KSeF.Client (Polish Ministry of
  Finance), QuestPDF, ClosedXML, MailKit, QRCoder, SkiaSharp, Serilog.
- Tests: xUnit, NSubstitute, AwesomeAssertions, TngTech.ArchUnitNET.xUnit.
- **Forbidden:** MediatR, AutoMapper, FluentAssertions 8+, NetArchTest, DevExpress, UraniumUI.
  Ask before adding any package. Versions only in `Directory.Packages.props`.

## Structure

```
AutoHandel.sln
db/                  001_schema.sql 002_reference_data.sql 003_demo_data.sql 004_views.sql scaffold.ps1 generate_schema.py
src/AutoHandel.Domain/          Entities/ (scaffold + *.Behavior.cs), ValueObjects/, Taxes/, Calculations/, Rules/,
                                Common/ (Result, Error, enums)
src/AutoHandel.Application/     Abstractions/ (ports), Common/ (CQRS-lite, decorators, ListCriteria),
                                <Feature>/ (commands, queries, handlers, validators, list items), DependencyInjection.cs
src/AutoHandel.Infrastructure/  Persistence/ (DbContext, Interceptors/, Repositories/, Queries/),
                                Integrations/ (Nbp, Gus, VatWhiteList, Vies, Nhtsa, Ksef), Documents/, Email/, Files/,
                                Security/, Time/, DependencyInjection.cs
src/AutoHandel.Presentation/    Views/, Views/Modals/, ViewModels/, ViewModels/Base/, Controls/, Helpers/ (RelayCommand,
                                converters), Navigation/, Dialogs/, Resources/Styles/ (Colors.xaml, Styles.xaml),
                                Resources/Strings/, MauiProgram.cs, AppShell.xaml
tests/AutoHandel.{Domain,Application,Infrastructure,Architecture}.Tests/
docs/                adr/, AutoHandel-dokumentacja.pdf, spec/ (PDF sources), NAMING.md, PLAN-BUDOWY.md,
                     DECISIONS.md, PYTANIA-KONTROLNE.md, manual-tests.md, claude-commands/ (copy of .claude/commands: /krok /wyjasnij /przeglad /przepytaj)
```

## Commands

```powershell
dotnet build AutoHandel.sln                        # warnings are errors
dotnet test AutoHandel.sln                         # all tests
dotnet test tests/AutoHandel.Domain.Tests          # fast domain tests
dotnet test --filter "FullyQualifiedName~Excise"   # selected tests
dotnet format --verify-no-changes                  # style check as in CI
dotnet build src/AutoHandel.Presentation -t:Run -f net10.0-windows10.0.19041.0   # run the app
sqlcmd -S localhost -E -C -d AutoHandel -i db/001_schema.sql   # run a SQL script (Windows auth)
./db/scaffold.ps1                                  # regenerate entities after a schema change
```

`db/scaffold.ps1`:
```powershell
dotnet ef dbcontext scaffold $env:AUTOHANDEL_DB Microsoft.EntityFrameworkCore.SqlServer `
  --project src/AutoHandel.Infrastructure --startup-project src/AutoHandel.Infrastructure `
  --output-dir ../AutoHandel.Domain/Entities --namespace AutoHandel.Domain.Entities `
  --context-dir Persistence --context AutoHandelDbContext `
  --context-namespace AutoHandel.Infrastructure.Persistence --no-onconfiguring --force
```

## Code conventions

- English identifiers. Polish legal terms stay: `Nip`, `Pesel`, `Pcc`, `Ksef`, `Vin`.
- PascalCase for types and members, `_camelCase` private fields, `I` prefix for interfaces (ports named by role:
  `IExchangeRateProvider`, not `INbpService`), `Is`/`Has`/`Can` for booleans, `Async` suffix + `CancellationToken ct` last.
- Commands/queries: `PurchaseVehicleCommand` + `PurchaseVehicleHandler`, `GetVehicleListQuery`. Views: `XxxPage` +
  `XxxViewModel`; modal windows in `Views/Modals`. List rows: `XxxListItem` (lecture: `XxxForView`).
- File-scoped namespaces, primary constructors for dependencies, `sealed` by default, `record` for DTOs.
- Nullable enabled, `TreatWarningsAsErrors`, `AnalysisLevel latest-recommended`.
- Short methods (about 20 lines), 0–3 parameters, no boolean flags that switch behaviour.
- Comments explain *why*. Every tax rule has a comment with its legal basis.
- Money always in `Money` (decimal, rounded to grosz AwayFromZero), never `double`. Time from `IClock`.
- Business failure = `Result.Failure(Error)`, not an exception. Exceptions only for technical failures.
- Every I/O method is `async` with a `CancellationToken`. No `.Result`, `.Wait()`, `async void` (except UI events).
- No logic in code-behind (`*.xaml.cs` only `InitializeComponent` and a BindingContext from DI).
- Compiled bindings: `x:DataType` in every view. Colours and spacing only from tokens in `Colors.xaml`/`Styles.xaml`.

## Patterns (and where)

- **MVVM**: `ViewModelBase`, `CollectionViewModel<T>` (list, filter, sort, paging – Template Method; lecture
  `KolekcjaViewModel`), `ItemViewModel<T>` (form with validation; lecture `ObiektViewModel`), `WizardViewModel`.
- **CQRS-lite without MediatR**: `ICommandHandler<TCommand,TResult>`, `IQueryHandler<TQuery,TResult>`, `IDispatcher`
  (creates a DI scope per call); decorators: logging → authorization → validation → handler.
- **Strategy**: `IPurchaseScenario` (Z1–Z9), `ISaleScenario` (S1–S5) in `Domain/Taxes`, chosen by `TaxEngine`.
- **State machine**: `VehicleStateMachine`. `VehicleStatus` (tinyint 1–8): 1 Opportunity, 2 Purchased, 3 InTransit,
  4 InPreparation, 5 ForSale, 6 Reserved, 7 Sold, 8 Abandoned. Transitions: Opportunity→Purchased|Abandoned;
  Purchased→InTransit|InPreparation; InTransit→InPreparation; InPreparation→ForSale; ForSale→Reserved|Sold|InPreparation;
  Reserved→ForSale|Sold.
- **Repository + Unit of Work** (`IUnitOfWork`), **short-lived DbContext per use case** (never one context for the
  lifetime of a window).
- **Engines + first instance by hand**: `CollectionViewModel<T>` with `TableDescriptor` for lists, `ItemViewModel<T>`
  with `FormDescriptor` and generic `SaveRecordCommand<TEntity>` for simple tables; business operations keep their
  own commands (ADR-022).
- **Navigation** (ADR-020): `GoToRootAsync` (`//route`) only for menu items, `GoToAsync(route, parameters)` for details,
  `IModalService.ShowAsync<TResult>` (`TaskCompletionSource`) for pickers in modal windows.
- **EF interceptors**: `TimestampInterceptor`, `SoftDeleteInterceptor`, `AuditInterceptor` (→ `AuditLog`).
- **Adapter** per integration: typed HttpClient + resilience policy, mapped to Application types.
- **Messenger** (`WeakReferenceMessenger`) for notifications between view models.

## Database

33 tables; the labs cover **all of them** (ADR-024): lists for 33, forms for 32 (`AuditLog` is system-only,
`PriceHistory` through the "Change price" action). Coverage matrix: appendix A of `docs/PLAN-BUDOWY.md`.
Conventions: PK `<Table>Id` int identity, FK `<Role>Id`, every table has
`IsActive bit DEFAULT 1`, `CreatedAt`, `UpdatedAt` (datetime2(0), UTC), `RowVersion` where edited concurrently,
money `decimal(12,2)`, rates `decimal(12,6)` (`db/101`, see DECISIONS). Constraint names: `PK_`, `FK_Child_Parent[_Role]`, `UQ_`, `IX_`, `CK_`, `DF_`.
Soft delete everywhere = **archive, never delete** (ADR-019): named query filter `QueryFilters.SoftDelete`;
archiving a dictionary still used by active rows returns `Result.Failure`; list projections through a required
navigation must not hide active rows (ignore the named filter on the dictionary or use a left join).
`db/001_schema.sql` is generated by
`db/generate_schema.py` – before release change the generator and regenerate, after release add `1xx_*.sql` scripts.

## Tests

- Domain: every tax scenario, calculator, value object and state transition has tests (`[Theory]`).
- Name: `Method_Condition_ExpectedResult`; Arrange / Act / Assert; one behaviour per test.
- Application: handlers with NSubstitute. Infrastructure: database recreated from `db/` scripts.
- Architecture: dependency rule and naming (ArchUnitNET). Never skip or disable a test to get green.
- Lists: a query-count test per list (no N+1); a bug gets a red test first, then the fix.

## Definition of Done (check before committing)

- [ ] works, including error paths and empty state; messages in Polish (resources)
- [ ] build with no warnings, all tests (incl. architecture) green, `dotnet format` clean
- [ ] business rules tested; light and dark theme; keyboard navigation
- [ ] `CHANGELOG.md` updated; ADR in `docs/adr/` if an architectural decision was made
- [ ] no personal data in logs/`AuditLog`; new personal columns added to `SensitiveColumns`
- [ ] short explanation for Krystian in Polish: what, why, likely lab question; new questions added to
      `docs/PYTANIA-KONTROLNE.md`

## Git

ADR-023. `main` is protected: never commit or push to it directly. One plan step = one branch (`feat/`, `fix/`,
`docs/`, `test/`, `chore/`) = one pull request with green CI, **squash merge**; the PR title is a Conventional
Commit in English (`feat(purchase): add purchase wizard`). Krystian sets tags `lab1`…`lab5` on `main` after showing
a stage and publishes a GitHub Release. Never `push --force`, never rewrite history. Ask Krystian before pushing.
