using FluentValidation;

namespace SBS_Flow.Application.ServiceExpenses.Commands.CreateServiceExpense
{
    public sealed class CreateServiceExpenseValidator
    : AbstractValidator<CreateServiceExpenseCommand>
    {
        public CreateServiceExpenseValidator()
        {
            RuleFor(x => x.ServiceOrderId)
                .NotEmpty();

            RuleFor(x => x.Description)
                .NotEmpty()
                .MaximumLength(250);

            RuleFor(x => x.Category)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Amount)
                .GreaterThan(0);

            RuleFor(x => x.IncurredAt)
                .NotEmpty();
        }
    }
}
