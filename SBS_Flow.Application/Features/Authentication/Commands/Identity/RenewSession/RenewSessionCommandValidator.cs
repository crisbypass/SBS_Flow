using FluentValidation;
using System.Security.Claims;

namespace SBS_Flow.Application.Features.Authentication.Commands.Identity.RenewSession
{
    public sealed class RenewSessionCommandValidator
    : AbstractValidator<RenewSessionCommand>
    {
        public RenewSessionCommandValidator()
        {
            RuleFor(x => x.Principal)
                .NotNull()
                .Must(principal =>
                    principal.Identity is { IsAuthenticated: true })
                .WithMessage("An authenticated principal is required.");

            RuleFor(x => x.Principal)
                .Must(principal =>
                    principal.FindFirst(ClaimTypes.NameIdentifier) is
                    { Value.Length: > 0 })
                .WithMessage("The user identifier is required.");
        }
    }
}
