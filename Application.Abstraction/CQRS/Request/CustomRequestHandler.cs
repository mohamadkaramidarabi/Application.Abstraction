
using Application.Abstraction.CQRS.Result;
using Core.Result;
using SimpleMediator;

namespace Application.Abstraction.CQRS.Request
{
    public abstract class CustomRequestHandler<TRequest, TResponse> : IRequestHandler<TRequest, Result<TResponse, SuccessResult, FailureResult>>
    where TRequest : IRequest<Result<TResponse, SuccessResult, FailureResult>>
    where TResponse : notnull
    {
        public abstract Task<Result<TResponse, SuccessResult, FailureResult>> Handle(TRequest request, CancellationToken cancellationToken);

        public IConfigureSuccessResultBuilder<TResponse, SuccessResult, FailureResult> Success(SuccessResult type)
        {
            return Result<TResponse, SuccessResult, FailureResult>
                .InitSuccess(type);
        }

        public IConfigureFailureResultBuilder<TResponse, SuccessResult, FailureResult> Failure(FailureResult type)
        {
            return Result<TResponse, SuccessResult, FailureResult>
                .InitFailure(type);
        }
    }
}
