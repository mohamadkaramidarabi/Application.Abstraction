using Application.Abstraction.CQRS.Result;
using Core.Result;
using SimpleMediator;

namespace Application.Abstraction.CQRS.Query
{
    public interface IQuery<TResponse> : IRequest<Result<TResponse,SuccessResult,FailureResult>>
        where TResponse : notnull;
}
