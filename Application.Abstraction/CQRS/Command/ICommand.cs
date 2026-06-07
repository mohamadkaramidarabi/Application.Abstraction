using Application.Abstraction.CQRS.Result;
using Core.Result;
using SimpleMediator;

namespace Application.Abstraction.CQRS.Command
{
    public interface ICommand : ICommand<Unit>;
    public interface ICommand<TResponse> : IRequest<Result<TResponse, SuccessResult, FailureResult>>;
}
