using FluentValidation;
using FluentValidation.Results;
using Mediator;

namespace SBS_Flow.Application.Behaviors
{
    public interface IValidationFailureResponse<TSelf>
    where TSelf : IValidationFailureResponse<TSelf>
    {
        static abstract TSelf BadRequest(
            IReadOnlyDictionary<string, string[]> errors);
    }

    public sealed class ValidationBehavior<TMessage, TResponse>(
    IEnumerable<IValidator<TMessage>> validators)
    : IPipelineBehavior<TMessage, TResponse>
    where TMessage : notnull, IMessage
    where TResponse : IValidationFailureResponse<TResponse>
    {
        public async ValueTask<TResponse> Handle(
            TMessage message,
            MessageHandlerDelegate<TMessage, TResponse> next,
            CancellationToken cancellationToken)
        {
            var context = new ValidationContext<TMessage>(message);
            var failures = new List<ValidationFailure>();

            foreach (var validator in validators)
            {
                var result = await validator.ValidateAsync(
                    context,
                    cancellationToken);

                failures.AddRange(result.Errors);
            }

            if (failures.Count > 0)
            {
                var errors = failures
                    .GroupBy(x => x.PropertyName)
                    .ToDictionary(
                        group => group.Key,
                        group => group.Select(x => x.ErrorMessage).ToArray());

                return TResponse.BadRequest(errors);
            }

            return await next(message, cancellationToken);
        }
    }
}
