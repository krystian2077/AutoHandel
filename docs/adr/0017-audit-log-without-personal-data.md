# ADR-017: Audit log without personal data

Status: accepted (12.12.2026)

## Context

`AuditInterceptor` (ADR-009) writes the old and new values of every changed column to `AuditLog.AuditValues`.
For `Customer` and `AppUser` this copies names, phone numbers, e-mail addresses, addresses and the PESEL into a
table that is never cleaned. GDPR (art. 5(1)(c) data minimisation, art. 17 right to erasure) makes that a problem:
erasing a customer would leave their data in the audit trail. The audit must show *that* a value changed and *who*
changed it, not the value itself.

## Decision

`SensitiveColumns` in `Infrastructure/Persistence/Interceptors` lists, per table, the columns that hold personal
data or secrets (e.g. `Customer.FirstName`, `Customer.Pesel`, `AppUser.PasswordHash`). For those columns the
interceptor writes `"***"` instead of the old and new value. A unit test checks that every listed column exists in
the EF model, so a typo or a renamed column fails the build. Logs (Serilog) follow the same rule: identifiers only.

## Consequences

- **Pro:** the audit trail can be kept for years without becoming a second customer register
- **Pro:** one list to review when a table gets a new personal column
- **Con:** the audit cannot restore an old personal value; restoring is done from the record itself or a backup
- **Con:** the list must be maintained by hand when the schema changes (guarded by the test)
