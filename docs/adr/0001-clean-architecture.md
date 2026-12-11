# ADR-001: Clean Architecture with four layers

Status: accepted (10.12.2026)

## Context

The system grows to 33 tables and more than ten external integrations (NBP, GUS, VIES, KSeF and others). Tax logic must be testable without a database or a window.

## Decision

Split the solution into Domain, Application, Infrastructure and Presentation. Dependencies point inwards only; Presentation references Infrastructure only in `MauiProgram.cs` for DI registration.

## Consequences

- **Pro:** tax rules and calculators are tested in isolation
- **Pro:** integrations can be replaced behind ports (interfaces in Application)
- **Con:** more projects and interfaces
- **Con:** the dependency rule must be guarded by ArchUnitNET tests (ADR-015)
