# ADR-019: Archive instead of delete, named query filters

Status: accepted (12.12.2026)

## Context

ADR-009 hides inactive rows with a global query filter. EF Core applies the filter also to the target of a
*required* navigation and turns it into an `INNER JOIN`. When a brand is archived, every vehicle of that brand
disappears from the vehicle list, although the vehicle is active. EF warns about it
(`PossibleIncorrectRequiredNavigationWithQueryFilterInteractionWarning`). Accounting records must never disappear
because a dictionary entry was archived.

## Decision

- The user "archives" a record (sets `IsActive = 0`); nothing is physically deleted.
- Archiving a dictionary that active records still use returns `Result.Failure` with the number of usages
  (e.g. "Brand is used by 3 vehicles"). Archiving an unused one is allowed.
- Soft delete uses the EF Core 10 *named* filter `HasQueryFilter(QueryFilters.SoftDelete, …)`. List projections
  that read a dictionary through a required navigation disable only that filter
  (`IgnoreQueryFilters([QueryFilters.SoftDelete])`) or use an explicit left join, and show the archived name with
  the suffix "(archiwum)".
- Pickers in forms show only active entries.
- An integration test reproduces the disappearing row and stays in the suite.

## Consequences

- **Pro:** history stays complete and readable; the bug is documented by a test
- **Pro:** named filters allow adding other filters later (e.g. per branch) without switching all of them off
- **Con:** list queries must be written with this rule in mind; the review checklist (`/przeglad`) checks it
