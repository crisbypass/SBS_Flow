using FluentValidation;

namespace SBS_Flow.Application.ServiceOrders.Commands.UpdateServiceOrder
{
    public sealed class UpdateServiceOrderValidator
            : AbstractValidator<UpdateServiceOrderCommand>
    {
        public UpdateServiceOrderValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(500);

            RuleFor(x => x.Location)
                .MaximumLength(250);

            RuleFor(x => x.EstimatedAmount)
                .GreaterThanOrEqualTo(0)
                .WithMessage("O valor estimado não pode ser negativo.");
        }
    }
}
