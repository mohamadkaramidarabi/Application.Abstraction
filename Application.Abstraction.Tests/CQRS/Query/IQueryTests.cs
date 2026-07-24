using Application.Abstraction.CQRS.Query;
using Application.Abstraction.CQRS.Result;
using Arrow.Core;
using Shouldly;
using SimpleMediator;

namespace Application.Abstraction.Tests.CQRS.Query;

public class IQueryTests
{
    [Fact]
    public void IQueryOfTResponse_ShouldExtendIRequestOfResult()
    {
        var query = new TestQuery();

        query.ShouldBeAssignableTo<IRequest<Either<Failure<FailureResult>, Success<string, SuccessResult>>>>();
        query.ShouldBeAssignableTo<IQuery<string>>();
    }

    private sealed record TestQuery : IQuery<string>;
}
