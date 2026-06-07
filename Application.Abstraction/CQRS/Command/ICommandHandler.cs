using Application.Abstraction.CQRS.Request;
using Application.Abstraction.CQRS.Result;
using Core.Result;

namespace Application.Abstraction.CQRS.Command
{

    public abstract class CommandHandler<TCommand> : CommandHandler<TCommand, Unit>
        where TCommand : ICommand, ICommand<Unit>;

    public abstract class CommandHandler<TCommand, TResponse> : CustomRequestHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse> where TResponse : notnull
    {
        public abstract override Task<Result<TResponse, SuccessResult, FailureResult>> Handle(TCommand request,
            CancellationToken cancellationToken);
    }
}
