using FluentValidation;
using SBS_Flow.Application.Abstractions.Communication.Email;
using SBS_Flow.Application.Common.Validators.Extensions;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.Login
{
    public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
    {
        public LoginCommandValidator(IEmailValidationPolicy policy)
        {
            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .AllowedEmailDomains(policy.AllowedDomains);

            RuleFor(x => x.Password)
                .NotEmpty();
        }
    }
}
