using Application.Abstraction.CQRS.Command;
using Application.Abstraction.CQRS.Query;
using Application.Abstraction.CQRS.Result;
using Arrow.Core;
using Shouldly;

namespace Application.Abstraction.Tests.CQRS.Request;

public class CustomRequestHandlerTests
{
    [Fact]
    public async Task CommandHandler_ShouldReturnSuccessResult()
    {
        var handler = new CreateItemCommandHandler();
        var result = await handler.Handle(new CreateItemCommand("widget"), CancellationToken.None);

        result.IsRight().ShouldBeTrue();
        var success = result.Fold(_ => throw new InvalidOperationException(), value => value);
        success.Status.ShouldBe(SuccessResult.Created);
        success.Data.ShouldBe("widget");
    }

    [Fact]
    public async Task QueryHandler_ShouldReturnFailureResult()
    {
        var handler = new GetItemQueryHandler();
        var result = await handler.Handle(new GetItemQuery(string.Empty), CancellationToken.None);

        result.IsLeft().ShouldBeTrue();
        var failure = result.Fold(value => value, _ => throw new InvalidOperationException());
        failure.Status.ShouldBe(FailureResult.Validation);
        failure.Errors.ShouldContain("Id cannot be empty");
    }

    [Fact]
    public async Task CommandHandlerWithoutResponse_ShouldReturnUnitSuccess()
    {
        var handler = new DeleteItemCommandHandler();
        var result = await handler.Handle(new DeleteItemCommand("42"), CancellationToken.None);

        result.IsRight().ShouldBeTrue();
        var success = result.Fold(_ => throw new InvalidOperationException(), value => value);
        success.Status.ShouldBe(SuccessResult.NoContent);
        success.Data.ShouldBe(Unit.Value);
    }

    private sealed record CreateItemCommand(string Name) : ICommand<string>;

    private sealed class CreateItemCommandHandler : CommandHandler<CreateItemCommand, string>
    {
        public override Task<Either<Failure<FailureResult>, Success<string, SuccessResult>>> Handle(
            CreateItemCommand request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(Success(SuccessResult.Created, request.Name));
        }
    }

    private sealed record DeleteItemCommand(string Id) : ICommand;

    private sealed class DeleteItemCommandHandler : CommandHandler<DeleteItemCommand>
    {
        public override Task<Either<Failure<FailureResult>, Success<Unit, SuccessResult>>> Handle(
            DeleteItemCommand request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(Success(SuccessResult.NoContent, Unit.Value));
        }
    }

    private sealed record GetItemQuery(string Id) : IQuery<string>;

    private sealed class GetItemQueryHandler : QueryHandler<GetItemQuery, string>
    {
        public override Task<Either<Failure<FailureResult>, Success<string, SuccessResult>>> Handle(
            GetItemQuery request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Id))
            {
                return Task.FromResult(Failure(FailureResult.Validation, "Validation failed", "Id cannot be empty"));
            }

            return Task.FromResult(Success(SuccessResult.Done, request.Id));
        }
    }
}
