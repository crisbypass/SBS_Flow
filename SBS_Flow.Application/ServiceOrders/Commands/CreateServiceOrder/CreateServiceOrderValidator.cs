using FluentValidation;

namespace SBS_Flow.Application.ServiceOrders.Commands.CreateServiceOrder
{
    public sealed class CreateServiceOrderValidator
    : AbstractValidator<CreateServiceOrderCommand>
    {
        public CreateServiceOrderValidator()
        {
            RuleFor(x => x.CustomerId)
                .NotEmpty()
                .WithMessage("Selecione um cliente.");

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
