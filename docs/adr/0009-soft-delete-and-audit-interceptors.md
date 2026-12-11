# ADR-009: Soft delete and audit log through EF interceptors

Status: accepted (10.12.2026)

## Context

Accounting documents must not disappear, and history of changes is needed (audit, GDPR).

## Decision

Every table has `IsActive`; EF has a global query filter on it. `TimestampInterceptor`, `SoftDeleteInterceptor` and `AuditInterceptor` (writes `AuditLog`) run on `SaveChanges`.

## Consequences

- **Pro:** no audit code in handlers
- **Pro:** deleted data can be restored
- **Con:** queries that need inactive rows must call `IgnoreQueryFilters()`
