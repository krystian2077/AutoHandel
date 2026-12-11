# ADR-005: CQRS-lite without MediatR

Status: accepted (10.12.2026)

## Context

Separating commands from queries keeps use cases small and readable. MediatR now requires a commercial licence.

## Decision

Own `ICommandHandler<TCommand,TResult>`, `IQueryHandler<TQuery,TResult>` and `IDispatcher`, with decorators (logging, authorization, validation) registered in DI.

## Consequences

- **Pro:** no licence risk, every line is explainable at the lab
- **Con:** dispatcher and decorators are maintained by us
