# ADR-022: Generic record forms for dictionaries, explicit commands for business operations

Status: accepted (12.12.2026)

## Context

ADR-024 puts forms for 32 tables in scope. Writing a command, handler, validator, view model and view by hand for
each table would produce about 160 files of nearly identical code. Business operations (purchase, sale,
reservation, payment) have real rules and must stay explicit (ADR-005, ADR-007).

## Decision

- Simple records (dictionaries and descriptive tables) are saved through a generic
  `SaveRecordCommand<TEntity>` handled by one handler, with a FluentValidation validator per table and a
  `FormDescriptor` that describes the fields (control type, required, format, picker).
- Business operations use their own commands and handlers (`PurchaseVehicleCommand`, `SellVehicleCommand`, …).
- The first form of each kind is written by hand by Krystian (`[R]` steps in `docs/PLAN-BUDOWY.md`) before the
  generic version is extracted from it.
- `Result` errors carry `PropertyName`; `ItemViewModel<TForm>` maps them to fields (`INotifyDataErrorInfo`), errors
  without a field go to the message bar.

## Consequences

- **Pro:** one tested save path for 20+ tables; adding a table means a descriptor and a validator
- **Pro:** business rules stay readable in dedicated handlers
- **Con:** the generic path is more abstract; the hand-written first form is the reference for explaining it at labs
