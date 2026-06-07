# Application.Abstraction

A lightweight .NET library that provides **CQRS abstractions** for application layers. Combine [SimpleMediator](https://www.nuget.org/packages/SimpleMediatorLib) with [Core.Result](https://www.nuget.org/packages/Core.Result) to return explicit success and failure outcomes from commands and queries.

## Features

- Command and query marker interfaces (`ICommand`, `IQuery<T>`)
- Base handlers with built-in `Success()` and `Failure()` builders
- Domain status enums (`SuccessResult`, `FailureResult`) for HTTP-friendly mapping
- JSON serialization support via `JsonStringEnumConverter`
- Zero boilerplate — handlers inherit fluent result building from `CustomRequestHandler`

## Installation

```bash
dotnet add package Application.Abstraction
```

Or via Package Manager:

```powershell
Install-Package Application.Abstraction
```

## Quick Start

### Define a command

```csharp
using Application.Abstraction.CQRS.Command;

public sealed record CreateItemCommand(string Name) : ICommand<string>;
```

### Implement a command handler

```csharp
using Application.Abstraction.CQRS.Command;
using Application.Abstraction.CQRS.Result;
using Core.Result;

public sealed class CreateItemCommandHandler : CommandHandler<CreateItemCommand, string>
{
    public override Task<Result<string, SuccessResult, FailureResult>> Handle(
        CreateItemCommand request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult<Result<string, SuccessResult, FailureResult>>(
            Success(SuccessResult.Created)
                .WithData(request.Name)
                .WithMessage("Item created")
                .Build());
    }
}
```

### Define a query

```csharp
using Application.Abstraction.CQRS.Query;

public sealed record GetItemQuery(string Id) : IQuery<ItemDto>;
```

### Implement a query handler

```csharp
using Application.Abstraction.CQRS.Query;
using Application.Abstraction.CQRS.Result;
using Core.Result;

public sealed class GetItemQueryHandler : QueryHandler<GetItemQuery, ItemDto>
{
    public override Task<Result<ItemDto, SuccessResult, FailureResult>> Handle(
        GetItemQuery request,
        CancellationToken cancellationToken)
    {
        var item = FindItem(request.Id);
        if (item is null)
        {
            return Task.FromResult<Result<ItemDto, SuccessResult, FailureResult>>(
                Failure(FailureResult.NotFound)
                    .WithMessage("Item not found")
                    .AppendErrors([$"No item with id '{request.Id}'"])
                    .Build());
        }

        return Task.FromResult<Result<ItemDto, SuccessResult, FailureResult>>(
            Success(SuccessResult.Done)
                .WithData(item)
                .Build());
    }
}
```

### Commands without a response payload

Use `ICommand` (alias for `ICommand<Unit>`) when an operation succeeds without returning data:

```csharp
public sealed record DeleteItemCommand(string Id) : ICommand;

public sealed class DeleteItemCommandHandler : CommandHandler<DeleteItemCommand>
{
    public override Task<Result<Unit, SuccessResult, FailureResult>> Handle(
        DeleteItemCommand request,
        CancellationToken cancellationToken)
    {
        return Task.FromResult<Result<Unit, SuccessResult, FailureResult>>(
            Success(SuccessResult.NoContent)
                .WithData(Unit.Value)
                .Build());
    }
}
```

## Status Enums

### `SuccessResult`

| Value | Typical use |
|-------|-------------|
| `Done` | General success |
| `Created` | Resource created (201) |
| `NoContent` | Success with no body (204) |
| `Modified` | Resource updated (200/204) |

### `FailureResult`

| Value | Typical use |
|-------|-------------|
| `Validation` | Invalid input (400) |
| `NotFound` | Resource missing (404) |
| `Unauthorized` | Authentication required (401) |
| `Forbidden` | Access denied (403) |
| `Server` | Unexpected error (500) |
| `Timeout` | Operation timed out (504) |

Map these statuses to HTTP responses, problem details, or integration events in your API layer — not inside domain handlers.

## API Overview

| Type | Description |
|------|-------------|
| `ICommand` | Marker for commands that return `Unit` |
| `ICommand<TResponse>` | Marker for commands that return a typed result |
| `IQuery<TResponse>` | Marker for queries that return a typed result |
| `CommandHandler<TCommand>` | Base handler for commands without a payload |
| `CommandHandler<TCommand, TResponse>` | Base handler for commands with a payload |
| `QueryHandler<TQuery, TResponse>` | Base handler for queries |
| `CustomRequestHandler<TRequest, TResponse>` | Shared base with `Success()` and `Failure()` helpers |

All handlers return `Result<TResponse, SuccessResult, FailureResult>` from [Core.Result](https://www.nuget.org/packages/Core.Result).

## Dependencies

- [Core.Result](https://www.nuget.org/packages/Core.Result) — Result pattern with fluent builder API
- [SimpleMediatorLib](https://www.nuget.org/packages/SimpleMediatorLib) — Lightweight in-process mediator

## Requirements

- .NET 10.0

## License

MIT
