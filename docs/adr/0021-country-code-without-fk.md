# ADR-021: Customer.CountryCode as an ISO code without a foreign key

Status: accepted (12.12.2026)

## Context

`Customer.CountryCode char(2)` (default `'PL'`) stores the customer's country, while `Purchase` references the
`Country` table by `CountryId`. A reviewer may ask why this column is not a foreign key.

## Decision

Keep `Customer.CountryCode` as an ISO 3166-1 alpha-2 code without a FK. The `Country`
table describes import countries with business data (customs, excise and transport rules); a customer's country of
residence is only an address attribute and can be any country in the world. The form validates the code against
the ISO list in code (FluentValidation) and shows the country name. A `CHECK` on the format may be added later by a
`1xx` script.

## Consequences

- **Pro:** the `Country` table stays a small list of import markets with tax meaning
- **Pro:** customers from any country can be entered without adding rows to a business table
- **Con:** two representations of "country" in the model; documented here and in `docs/NAMING.md`
