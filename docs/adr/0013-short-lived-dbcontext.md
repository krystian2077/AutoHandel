# ADR-013: Short-lived DbContext per use case

Status: accepted (10.12.2026)

## Context

A desktop app runs for hours. A long-lived context leaks memory and shows stale data.

## Decision

The dispatcher creates a DI scope (`IServiceScopeFactory`) per command or query; each scope has its own `DbContext`. Screens never share a context.

## Consequences

- **Pro:** fresh data and predictable memory use
- **Con:** entities are not tracked across screens; forms work on DTOs
