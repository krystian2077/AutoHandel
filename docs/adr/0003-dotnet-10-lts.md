# ADR-003: Use .NET 10 LTS instead of .NET 11

Status: accepted (10.12.2026)

## Context

.NET 10 is LTS with support until 14.11.2028. .NET 11 is STS with the same end of support, and some libraries (CommunityToolkit.Maui 16) target net10.

## Decision

Target .NET 10 (`global.json` pins SDK 10.0.4xx with `latestPatch`).

## Consequences

- **Pro:** stable packages and long support
- **Con:** move to .NET 12 LTS planned for 2027
