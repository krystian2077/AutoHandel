# ADR-015: ArchUnitNET instead of NetArchTest

Status: accepted (10.12.2026)

## Context

NetArchTest has not been developed since 2021. ArchUnitNET is active and Apache-2.0 licensed.

## Decision

Use `TngTech.ArchUnitNET.xUnit` for architecture tests (dependency rule, naming).

## Consequences

- **Pro:** architecture rules run as tests in CI
- **Con:** one more test library to learn
