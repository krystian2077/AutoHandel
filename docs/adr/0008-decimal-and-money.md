# ADR-008: decimal and a Money value object

Status: accepted (10.12.2026)

## Context

Rounding errors of `double` in amounts are unacceptable.

## Decision

All amounts use `decimal` wrapped in a `Money` value object that rounds to the grosz (AwayFromZero) and always carries its currency.

## Consequences

- **Pro:** rounding happens in one place
- **Pro:** an amount cannot lose its currency
- **Con:** conversions to and from `decimal` at the edges
