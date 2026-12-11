# ADR-012: Hand-written syllabus mechanisms before libraries

Status: accepted (10.12.2026)

## Context

The lecturer asks about understanding the code. The syllabus requires Command, validation and `INotifyPropertyChanged`.

## Decision

Write `RelayCommand`, `AsyncRelayCommand`, `ViewModelBase` and `INotifyDataErrorInfo` validation by hand. CommunityToolkit.Mvvm only after the labs and with explicit consent.

## Consequences

- **Pro:** every mechanism can be explained line by line
- **Con:** more boilerplate than source generators
