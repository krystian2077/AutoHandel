# ADR-024: Lab scope covers all 33 tables

Status: accepted (12.12.2026). Partially supersedes ADR-010 ("the labs grade the core 16 tables").

## Context

The course requires lists, forms and foreign-key forms "for tables" of the student's own model. After lab 1 the
lecturer confirmed that he knows the size of the project and accepts its full scope. Showing only 16 tables would
leave half of the database without a user interface and weaken the claim that the model is real.

## Decision

- Requirements 3 and 4 (lists and forms of tables without FK): all 9 tables without FK.
- Requirements 5 and 6 (lists and forms of tables with FK, FK chosen in modal windows): all 24 tables with FK.
- Exceptions with a reason: `AuditLog` has a list and a detail view but no form (rows are written only by
  `AuditInterceptor`, manual rows would defeat the audit); `PriceHistory` gets rows through the business action
  "Change price" on the vehicle card instead of a free form.
- To keep this affordable, list and form *engines* are built once (`CollectionViewModel<T>`, ADR-022) and the
  first instance of each kind is written by hand.
- The coverage matrix (table → list step → form step → lab) is appendix A of `docs/PLAN-BUDOWY.md`.

## Consequences

- **Pro:** every table of the model is visible and editable; nothing is "only in the database"
- **Pro:** strong position at the oral questions: any table can be opened and explained
- **Con:** more work per lab; the plan schedules lists of FK tables in lab 3 and their forms in lab 4
