# ADR-004: Use .NET MAUI (Windows) instead of WPF

Status: accepted (10.12.2026)

## Context

The labs use .NET MAUI; the syllabus mentions WPF. MVVM, Binding and Command work the same way in both.

## Decision

Build the desktop app in .NET MAUI, Windows target only (`net10.0-windows10.0.19041.0`, unpackaged).

## Consequences

- **Pro:** consistent with the labs
- **Pro:** a macOS build is possible later
- **Con:** some MAUI controls on Windows are less mature than WPF ones
