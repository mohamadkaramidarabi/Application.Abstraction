using Application.Abstraction.CQRS.Request;
using Application.Abstraction.CQRS.Result;
using Core.Result;
using SimpleMediator;

namespace Application.Abstraction.CQRS.Query
{
    public abstract class QueryHandler<TQuery, TResponse> : CustomRequestHandler<TQuery, TResponse>
        where TQuery : IRequest<Result<TResponse, SuccessResult, FailureResult>>
        where TResponse : notnull
    {
        public abstract override Task<Result<TResponse, SuccessResult, FailureResult>> Handle(TQuery request, CancellationToken cancellationToken);
    }
}
