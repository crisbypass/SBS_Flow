using FluentValidation;

namespace SBS_Flow.Application.ServiceExpenses.Commands.DeleteServiceExpense
{
    public sealed class DeleteServiceExpenseValidator
    : AbstractValidator<DeleteServiceExpenseCommand>
    {
        public DeleteServiceExpenseValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();
        }
    }
}
