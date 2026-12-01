using FluentValidation;

namespace SBS_Flow.Application.ServiceExpenses.Commands.UpdateServiceExpense
{
    public sealed class UpdateServiceExpenseValidator
        : AbstractValidator<UpdateServiceExpenseCommand>
    {
        public UpdateServiceExpenseValidator()
        {
            RuleFor(x => x.Id)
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
