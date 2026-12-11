# ADR-007: Strategy per tax scenario

Status: accepted (10.12.2026)

## Context

A purchase can fall under 9 tax combinations (Z1–Z9), a sale under 5 (S1–S5). They differ in duty, excise, PCC, import VAT, deduction rights and VAT margin. An if/switch ladder in one service would grow with every change of law.

## Decision

Each scenario is a separate class implementing `IPurchaseScenario` or `ISaleScenario`. `TaxEngine` picks the strategy by the scenario code from the `TaxScenario` table.

## Consequences

- **Pro:** each scenario has its own unit tests with numeric examples
- **Pro:** a new regulation is a new class, existing ones stay closed (OCP)
- **Con:** more files; shared calculations go to `ImportCalculator`
