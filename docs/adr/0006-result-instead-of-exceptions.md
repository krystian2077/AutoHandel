# ADR-006: Result instead of exceptions for business rules

Status: accepted (10.12.2026)

## Context

A refused sale (for example a reserved car) is a normal case, not a failure.

## Decision

Business failures return `Result.Failure(Error)`. Exceptions are used only for technical failures (database down, network error).

## Consequences

- **Pro:** error paths are explicit in method signatures
- **Pro:** messages map to Polish UI texts
- **Con:** callers must check the result
