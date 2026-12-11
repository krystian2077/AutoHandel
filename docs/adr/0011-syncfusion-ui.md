# ADR-011: Syncfusion as the main UI library

Status: accepted (10.12.2026)

## Context

Data grid, charts and calendar should share one style. The Syncfusion Community licence is free.

## Decision

Use Syncfusion .NET MAUI controls. Until the licence key exists, plain MAUI controls are used; LiveCharts2 is the fallback for charts.

## Consequences

- **Pro:** consistent, feature-rich controls
- **Con:** licence key kept in configuration, never in the repo
- **Con:** licence risk mitigated by the LiveCharts2 plan B
