# ADR-010: Full database from lab 1

Status: accepted (10.12.2026). The sentence about the lab scope is superseded by ADR-024 (12.12.2026).

## Context

The application is built as the target product; changing the schema later is more expensive.

## Decision

Create all 33 tables (32 from the documentation plus `CompanySetting`) with scripts 001–003 from the start. The labs grade the core 16 tables; the rest waits in the database.

## Consequences

- **Pro:** no disruptive schema changes later
- **Con:** more tables to explain at lab 1 than are used yet
