# Architecture Decision Records

Format: Michael Nygard, *Documenting Architecture Decisions*. Decisions are never deleted;
a newer ADR may supersede an older one and both are marked.

| ADR | Decision | Status |
|---|---|---|
| [001](0001-clean-architecture.md) | Clean Architecture with four layers | accepted |
| [002](0002-database-first.md) | Database-first with entities scaffolded into Domain | accepted |
| [003](0003-dotnet-10-lts.md) | Use .NET 10 LTS instead of .NET 11 | accepted |
| [004](0004-maui-windows.md) | Use .NET MAUI (Windows) instead of WPF | accepted |
| [005](0005-cqrs-lite-without-mediatr.md) | CQRS-lite without MediatR | accepted |
| [006](0006-result-instead-of-exceptions.md) | Result instead of exceptions for business rules | accepted |
| [007](0007-strategy-per-tax-scenario.md) | Strategy per tax scenario | accepted |
| [008](0008-decimal-and-money.md) | decimal and a Money value object | accepted |
| [009](0009-soft-delete-and-audit-interceptors.md) | Soft delete and audit log through EF interceptors | accepted |
| [010](0010-full-database-from-lab-1.md) | Full database from lab 1 | accepted, lab scope superseded by 024 |
| [011](0011-syncfusion-ui.md) | Syncfusion as the main UI library | accepted |
| [012](0012-hand-written-syllabus-mechanisms.md) | Hand-written syllabus mechanisms before libraries | accepted |
| [013](0013-short-lived-dbcontext.md) | Short-lived DbContext per use case | accepted |
| [014](0014-tax-rates-in-code.md) | Tax rates in code with effective dates | accepted |
| [015](0015-archunitnet.md) | ArchUnitNET instead of NetArchTest | accepted |
| [016](0016-english-identifiers.md) | English identifiers | accepted |
| [017](0017-audit-log-without-personal-data.md) | Audit log without personal data | accepted |
| [018](0018-pesel-encryption.md) | PESEL encryption (AES-GCM, DPAPI) and blind index | accepted |
| [019](0019-archive-instead-of-delete.md) | Archive instead of delete, named query filters | accepted |
| [020](0020-navigation-and-modals.md) | Navigation and modal windows | accepted |
| [021](0021-country-code-without-fk.md) | `Customer.CountryCode` as an ISO code without a FK | accepted |
| [022](0022-generic-forms-and-business-commands.md) | Generic record forms, explicit business commands | accepted |
| [023](0023-git-workflow.md) | Git workflow: protected main, one PR per step | accepted |
| [024](0024-scope-all-tables.md) | Lab scope covers all 33 tables | accepted |
| [025](0025-linked-view-model-sources-in-tests.md) | View model base classes tested through linked source files | accepted |
