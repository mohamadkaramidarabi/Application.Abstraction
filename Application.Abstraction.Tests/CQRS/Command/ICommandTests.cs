using Application.Abstraction.CQRS.Command;
using Application.Abstraction.CQRS.Result;
using Arrow.Core;
using Shouldly;
using SimpleMediator;

namespace Application.Abstraction.Tests.CQRS.Command;

public class ICommandTests
{
    [Fact]
    public void ICommand_ShouldExtendICommandOfUnit()
    {
        var command = new TestCommand();

        command.ShouldBeAssignableTo<ICommand<Unit>>();
        command.ShouldBeAssignableTo<IRequest<Either<Failure<FailureResult>, Success<Unit, SuccessResult>>>>();
    }

    [Fact]
    public void ICommandOfTResponse_ShouldExtendIRequestOfResult()
    {
        var command = new TestCommandWithResponse();

        command.ShouldBeAssignableTo<IRequest<Either<Failure<FailureResult>, Success<int, SuccessResult>>>>();
        command.ShouldBeAssignableTo<ICommand<int>>();
    }

    private sealed record TestCommand : ICommand;

    private sealed record TestCommandWithResponse : ICommand<int>;
}
