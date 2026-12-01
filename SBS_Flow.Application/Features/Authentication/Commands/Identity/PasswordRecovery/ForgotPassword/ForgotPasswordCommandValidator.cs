using FluentValidation;
using SBS_Flow.Application.Abstractions.Communication.Email;
using SBS_Flow.Application.Common.Validators.Extensions;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.PasswordRecovery.ForgotPassword
{
    public sealed class ForgotPasswordCommandValidator
    : AbstractValidator<ForgotPasswordCommand>
    {
        public ForgotPasswordCommandValidator(IEmailValidationPolicy policy)
        {
            RuleFor(command => command.Email)
                .NotEmpty()
                .WithMessage("O e-mail é obrigatório.")
                .EmailAddress()
                .WithMessage("O e-mail informado é inválido.")
                .AllowedEmailDomains(policy.AllowedDomains);
        }
    }
}
