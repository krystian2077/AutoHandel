# ADR-016: English identifiers

Status: accepted (10.12.2026)

## Context

The specification (PDF) uses Polish identifiers. The project is also a portfolio piece for an international audience, and mixing Polish and English names in code is confusing.

## Decision

Tables, columns, classes, methods, comments and commits are in English, mapped from the Polish names with `docs/NAMING.md`. UI texts stay Polish in `AppResources.resx`. Polish legal terms stay: `Nip`, `Pesel`, `Pcc`, `Ksef`, `Vin`, scenario codes `Z1–Z9`, `S1–S5`.

## Consequences

- **Pro:** readable for any .NET developer
- **Con:** names differ from the PDF; `NAMING.md` is the dictionary
