using FluentValidation;

namespace SBS_Flow.Application.Common.Validators.Extensions
{
    public static class EmailValidationExtensions
    {
        public static IRuleBuilderOptions<T, string> AllowedEmailDomains<T>(
            this IRuleBuilder<T, string> ruleBuilder,
            IEnumerable<string> allowedDomains)
        {
            ArgumentNullException.ThrowIfNull(allowedDomains);

            var domains = allowedDomains.ToHashSet(
                StringComparer.OrdinalIgnoreCase);

            return ruleBuilder.Must(email =>
            {
                if (domains.Count == 0)
                    return true;

                var separator = email.LastIndexOf('@');

                if (separator < 0)
                    return false;

                var domain = email[(separator + 1)..];

                return domains.Contains(domain);
            })
            .WithMessage("O domínio do e-mail não é permitido.");
        }
    }
}
