using Application.Abstraction.CQRS.Result;
using Arrow.Core;
using SimpleMediator;

namespace Application.Abstraction.CQRS.Query
{
    public interface IQuery<TResponse> : IRequest<Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>>
        where TResponse : notnull;
}
