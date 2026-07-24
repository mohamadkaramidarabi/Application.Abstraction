using Application.Abstraction.CQRS.Result;
using Arrow.Core;
using SimpleMediator;

namespace Application.Abstraction.CQRS.Command
{
    public interface ICommand : ICommand<Unit>;
    public interface ICommand<TResponse> : IRequest<Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>>;
}
