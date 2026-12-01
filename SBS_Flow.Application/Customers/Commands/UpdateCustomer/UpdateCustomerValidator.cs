using FluentValidation;
using SBS_Flow.Application.Customers.Commands.UpdateCustomer.SBS_Flow.Application.Customers.Commands.UpdateCustomer;

namespace SBS_Flow.Application.Customers.Commands.UpdateCustomer
{
    public sealed class UpdateCustomerValidator
           : AbstractValidator<UpdateCustomerCommand>
    {
        public UpdateCustomerValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(x => x.Phone)
            .NotEmpty()
            .MaximumLength(30)
            .Matches(@"^\(\d{2}\) (?:\d{4}-\d{4}|9\d{4}-\d{4})$")
            .WithMessage("Informe um telefone válido com DDD.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .MaximumLength(254)
                .EmailAddress();
        }
    }
}
