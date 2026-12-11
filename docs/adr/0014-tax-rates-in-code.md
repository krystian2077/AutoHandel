# ADR-014: Tax rates in code with effective dates

Status: accepted (10.12.2026)

## Context

Excise, duty and VAT rates change rarely but they do change. Separate tables for each rate would multiply the schema.

## Decision

Keep rates in code (for example an excise rate table) with effective-from dates. Overrides are possible in Settings without a new table.

## Consequences

- **Pro:** rates are versioned with the code and tested
- **Pro:** historical calculations use the rate valid on the transaction date
- **Con:** a new rate needs a release unless overridden in Settings
