# ADR-020: Navigation and modal windows

Status: accepted (12.12.2026)

## Context

`ShellNavigationService` always navigated with an absolute route (`//route`), which resets the navigation stack.
That is right for the side menu but wrong for a detail page (no way back) and there was no way to open a modal
window and get a value back, which requirement 6 (adding records with foreign keys chosen in modal windows) needs.

## Decision

- `INavigationService`: `GoToRootAsync(route)` for menu items (absolute, `//route`), `GoToAsync(route, parameters)`
  for detail and form pages (relative, routes registered with `Routing.RegisterRoute`), `GoBackAsync()`.
  Parameters reach the view model through `IQueryAttributable`.
- `IModalService.ShowAsync<TResult>(page)` pushes a modal page (`PushModalAsync`) and awaits a
  `TaskCompletionSource<TResult?>`; the modal completes it with the chosen item or `null` (cancel, Esc).
- View models depend only on these interfaces; tests use fakes.

## Consequences

- **Pro:** a form reads like a normal method call: `var customer = await modals.ShowAsync<CustomerListItem>(...)`
- **Pro:** navigation is testable without MAUI
- **Con:** each modal must complete its `TaskCompletionSource` on every exit path, otherwise the caller waits forever
  (covered by a base class `ModalViewModel<TResult>`)
