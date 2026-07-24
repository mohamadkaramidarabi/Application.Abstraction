# Application.Abstraction

CQRS abstractions for .NET application layers using SimpleMediator and Arrow's `Either` result type.

## Installation

```bash
dotnet add package Application.Abstraction
```

## Example

```csharp
using Application.Abstraction.CQRS.Command;
using Application.Abstraction.CQRS.Result;
using Arrow.Core;

public sealed record CreateItemCommand(string Name) : ICommand<string>;

public sealed class CreateItemCommandHandler : CommandHandler<CreateItemCommand, string>
{
    public override Task<Either<Failure<FailureResult>, Success<string, SuccessResult>>> Handle(
        CreateItemCommand request, CancellationToken cancellationToken) =>
        Task.FromResult(Success(SuccessResult.Created, request.Name));
}
```

Handlers return `Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>`.
Use `Fold`, `IsLeft`, and `IsRight` from Arrow to consume outcomes.

## Dependencies

- [Arrow](https://github.com/mohamadkaramidarabi/Arrow)
- [SimpleMediatorLib](https://www.nuget.org/packages/SimpleMediatorLib)

## Requirements

- .NET 10.0
