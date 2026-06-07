using Application.Abstraction.CQRS.Query;
using Application.Abstraction.CQRS.Result;
using Core.Result;
using Shouldly;
using SimpleMediator;

namespace Application.Abstraction.Tests.CQRS.Query;

public class IQueryTests
{
    [Fact]
    public void IQueryOfTResponse_ShouldExtendIRequestOfResult()
    {
        var query = new TestQuery();

        query.ShouldBeAssignableTo<IRequest<Result<string, SuccessResult, FailureResult>>>();
        query.ShouldBeAssignableTo<IQuery<string>>();
    }

    private sealed record TestQuery : IQuery<string>;
}
