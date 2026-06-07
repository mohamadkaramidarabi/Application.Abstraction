using Application.Abstraction.CQRS.Command;
using Application.Abstraction.CQRS.Query;
using Application.Abstraction.CQRS.Result;
using Core.Result;
using Shouldly;

namespace Application.Abstraction.Tests.CQRS.Request;

public class CustomRequestHandlerTests
{
    [Fact]
    public async Task CommandHandler_ShouldReturnSuccessResult()
    {
        var handler = new CreateItemCommandHandler();
        var result = await handler.Handle(new CreateItemCommand("widget"), CancellationToken.None);

        result.ShouldBeOfType<Success<string, SuccessResult, FailureResult>>();
        var success = (Success<string, SuccessResult, FailureResult>)result;
        success.Status.ShouldBe(SuccessResult.Created);
        success.Data.ShouldBe("widget");
    }

    [Fact]
    public async Task QueryHandler_ShouldReturnFailureResult()
    {
        var handler = new GetItemQueryHandler();
        var result = await handler.Handle(new GetItemQuery(string.Empty), CancellationToken.None);

        result.ShouldBeOfType<Failure<string, SuccessResult, FailureResult>>();
        var failure = (Failure<string, SuccessResult, FailureResult>)result;
        failure.Status.ShouldBe(FailureResult.Validation);
        failure.Errors.ShouldContain("Id cannot be empty");
    }

    [Fact]
    public async Task CommandHandlerWithoutResponse_ShouldReturnUnitSuccess()
    {
        var handler = new DeleteItemCommandHandler();
        var result = await handler.Handle(new DeleteItemCommand("42"), CancellationToken.None);

        result.ShouldBeOfType<Success<Unit, SuccessResult, FailureResult>>();
        var success = (Success<Unit, SuccessResult, FailureResult>)result;
        success.Status.ShouldBe(SuccessResult.NoContent);
        success.Data.ShouldBe(Unit.Value);
    }

    private sealed record CreateItemCommand(string Name) : ICommand<string>;

    private sealed class CreateItemCommandHandler : CommandHandler<CreateItemCommand, string>
    {
        public override Task<Result<string, SuccessResult, FailureResult>> Handle(
            CreateItemCommand request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult<Result<string, SuccessResult, FailureResult>>(
                Success(SuccessResult.Created)
                    .WithData(request.Name)
                    .Build());
        }
    }

    private sealed record DeleteItemCommand(string Id) : ICommand;

    private sealed class DeleteItemCommandHandler : CommandHandler<DeleteItemCommand>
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

    private sealed record GetItemQuery(string Id) : IQuery<string>;

    private sealed class GetItemQueryHandler : QueryHandler<GetItemQuery, string>
    {
        public override Task<Result<string, SuccessResult, FailureResult>> Handle(
            GetItemQuery request,
            CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(request.Id))
            {
                return Task.FromResult<Result<string, SuccessResult, FailureResult>>(
                    Failure(FailureResult.Validation)
                        .WithMessage("Validation failed")
                        .AppendErrors(["Id cannot be empty"])
                        .Build());
            }

            return Task.FromResult<Result<string, SuccessResult, FailureResult>>(
                Success(SuccessResult.Done)
                    .WithData(request.Id)
                    .Build());
        }
    }
}
