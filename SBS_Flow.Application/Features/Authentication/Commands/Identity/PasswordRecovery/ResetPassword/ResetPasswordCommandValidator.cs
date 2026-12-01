using FluentValidation;
using SBS_Flow.Application.Abstractions.Communication.Email;
using SBS_Flow.Application.Common.Validators.Extensions;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.PasswordRecovery.ResetPassword
{
    public sealed class ResetPasswordCommandValidator
    : AbstractValidator<ResetPasswordCommand>
    {
        public ResetPasswordCommandValidator(IEmailValidationPolicy policy)
        {
            RuleFor(command => command.Email)
                .NotEmpty()
                .WithMessage("O e-mail é obrigatório.")
                .EmailAddress()
                .WithMessage("O e-mail informado é inválido.")
                .AllowedEmailDomains(policy.AllowedDomains);

            RuleFor(command => command.Token)
                .NotEmpty()
                .WithMessage("O token de recuperação é obrigatório.");

            RuleFor(command => command.NewPassword)
                .NotEmpty()
                .WithMessage("A nova senha é obrigatória.");
        }
    }
}
