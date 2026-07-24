using Application.Abstraction.CQRS.Request;
using Application.Abstraction.CQRS.Result;
using Arrow.Core;
using SimpleMediator;

namespace Application.Abstraction.CQRS.Query
{
    public abstract class QueryHandler<TQuery, TResponse> : CustomRequestHandler<TQuery, TResponse>
        where TQuery : IRequest<Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>>
        where TResponse : notnull
    {
        public abstract override Task<Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>> Handle(TQuery request, CancellationToken cancellationToken);
    }
}
