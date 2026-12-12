# ADR-025: View model base classes tested through linked source files

Status: accepted (13.12.2026)

## Context

The list engine (`CollectionViewModel`, `TableDescriptor`, `ListFilter`, `ColumnHeader`) lives in
`AutoHandel.Presentation`, a MAUI application for Windows (`net10.0-windows10.0.19041.0`, output type exe).
The test projects are plain `net10.0` and cannot reference it. The engine has real logic that must be tested:
paging, the 300 ms search delay, cancelling an older query, sorting and filters.

## Decision

- `tests/AutoHandel.Presentation.Tests` (`net10.0`) compiles the source files of `ViewModels/Base` and the
  hand-written commands (`RelayCommand`, `AsyncRelayCommand`, `IErrorHandler`) as linked files
  (`<Compile Include=... Link=... />`). The tests run exactly the code the application runs.
- Files in `ViewModels/Base` use only .NET types (`ObservableCollection`, `ICommand`, `INotifyPropertyChanged`),
  never MAUI types. A MAUI type there breaks the test build, which is the signal.
- Rejected: a separate class library `AutoHandel.Presentation.Core` for view models. Cleaner for a large team,
  but one more project, more references and architecture rules for a one-person project.

## Consequences

- **Pro:** the list engine is covered by fast unit tests with NSubstitute, no window needed
- **Pro:** no change to the solution structure or the dependency rule
- **Con:** the linked files are compiled twice (app and tests); the comment in the test project explains why
- **Con:** concrete view models (`BrandsViewModel` …) use `AppResources` and stay untested; they hold no logic
