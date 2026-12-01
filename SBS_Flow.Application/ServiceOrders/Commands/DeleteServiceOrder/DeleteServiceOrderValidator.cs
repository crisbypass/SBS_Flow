using FluentValidation;

namespace SBS_Flow.Application.ServiceOrders.Commands.DeleteServiceOrder
{
    public sealed class DeleteServiceOrderValidator
    : AbstractValidator<DeleteServiceOrderCommand>
    {
        public DeleteServiceOrderValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();
        }
    }
}
