
using Application.Abstraction.CQRS.Result;
using Arrow.Core;
using SimpleMediator;

namespace Application.Abstraction.CQRS.Request
{
    public abstract class CustomRequestHandler<TRequest, TResponse> : IRequestHandler<TRequest, Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>>
    where TRequest : IRequest<Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>>
    where TResponse : notnull
    {
        public abstract Task<Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>> Handle(TRequest request, CancellationToken cancellationToken);

        protected Either<Failure<FailureResult>, Success<TResponse, SuccessResult>> Success(SuccessResult status, TResponse data) =>
            new Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>.Right(new Success<TResponse, SuccessResult>(status, data));

        protected Either<Failure<FailureResult>, Success<TResponse, SuccessResult>> Failure(FailureResult status, string? message = null, params string[] errors) =>
            new Either<Failure<FailureResult>, Success<TResponse, SuccessResult>>.Left(new Failure<FailureResult>(status, errors, message));
    }
}
