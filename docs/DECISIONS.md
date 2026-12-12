# AutoHandel – decisions and open items

As of 10.12.2026. Claude Code: treat "Settled" as binding. Before doing anything that depends on an item
under "Open", ask Krystian (in Polish).

## Settled
- **Architecture:** Clean Architecture, 4 projects + 4 test projects (PDF ch. 11–19). The lecturer accepted
  this structure. It replaces the older 5-project split (App/Core/Data/Integracje/Tests) in the Claude Docs plan.
- **Identifiers in English** (ADR-016): tables, columns, classes, methods, comments, commits. Map from the
  Polish names used in the PDF: `docs/NAMING.md`. UI texts stay Polish (`AppResources.resx`). Polish legal
  terms stay as they are: `Nip`, `Pesel`, `Pcc`, `Ksef`, tax scenario codes `Z1–Z9`, `S1–S5`.
- **Database:** 33 tables = 32 from the documentation + `CompanySetting` (key–value). `Location` has a FK to
  `Branch`, so 9 tables have no FK and 24 have FKs (46 FKs). Course minimum (≥ 8 tables, ≥ 4 with FK) met.
  Scripts `db/001_schema.sql` and `db/002_reference_data.sql` tested twice on SQL Server 2025 (Developer and Express) and 2022 (idempotent).
- **Server:** SQL Server 2025 Enterprise Developer (installed 10.12.2026), default instance `MSSQLSERVER`,
  server `localhost`, Windows auth. Use only features also available in Express (the app must run on Express
  for other users, e.g. from the portfolio README). Connection strings in user
  environment variables `AUTOHANDEL_DB` and `AUTOHANDEL_TEST_DB` (integration tests, database `AutoHandel_Test`).
- **Vehicle statuses:** 8 (Opportunity, Purchased, InTransit, InPreparation, ForSale, Reserved, Sold, Abandoned),
  values 1–8 in `CLAUDE.md` and in the database CHECK.
- **Charts:** Syncfusion; LiveCharts2 only as a fallback (e.g. until the licence key is registered).
- **Platform:** .NET 10 LTS, MAUI Windows only, database-first (no EF migrations), own RelayCommand and validation.
- **Tooling:** Git, GitHub account, Rider + DataGrip, Claude Code running locally on Windows.
- **Lab 1:** Saturday 12.12.2026, 18:00. Scope: database + menu/navigation (plan: "Ścieżka na lab 1").
- **After the labs:** F6 customer & service, F7 finance, F8 company & security, F9 market & integrations, F10 product 1.0.
- **Out of scope:** leasing and credit.
- **Exchange rates `decimal(12,6)`** (11.12.2026, deviation from PDF ch. 20, which says `decimal(10,4)`): NBP quotes
  JPY with 6 decimals (0.024677); 4 decimals gave ~56 zł error per car. Changed by `db/101_widen_exchange_rates.sql`
  (Purchase, VehicleCost, SalesDocument `NbpRate`). Script order on a new database: 001, 002, 101, 003.
- **New rows are marked active in code** (11.12.2026): EF Core 10 uses `true` as the sentinel of a `bool` whose
  database default is 1, so a new entity (C# default `false`) would be inserted with `IsActive = 0` and hidden by
  the query filter. `SoftDeleteInterceptor` sets `IsActive = true` on every added row. Covered by integration tests.

## Open (confirm with Krystian)
- [ ] GitHub repository name; private until the end of the semester, public afterwards (portfolio)? Recommended: private now.
- [ ] Dates of labs 2–5.
- [ ] Syncfusion Community licence key (register at syncfusion.com) – needed from the first chart (step 3.x).
- [ ] GUS BIR key (application; a public test key exists) – needed in step 5.5.
- [ ] KSeF test environment token – needed in F9.
- [ ] Excise rates for HEV/PHEV in 2026 – check the act before step 2.5.
- [ ] Consignment (Z9): is the consignment contract stored as a `Purchase` row? Demo data has none. Decide before step 4.2.
