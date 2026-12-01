using Microsoft.Extensions.Options;

namespace SBS_Flow.Infrastructure.Communication.Email
{
    public sealed class EmailOptionsValidator :
        IValidateOptions<EmailProviderOptions>,
        IValidateOptions<EmailValidationOptions>
    {
        public ValidateOptionsResult Validate(
            string? name,
            EmailProviderOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            var errors = new List<string>();

            if (string.IsNullOrWhiteSpace(options.Host))
                errors.Add("EmailProvider:Host must be provided.");

            if (options.Port is < 1 or > 65535)
                errors.Add("EmailProvider:Port must be between 1 and 65535.");

            if (string.IsNullOrWhiteSpace(options.SenderAddress))
                errors.Add("EmailProvider:SenderAddress must be provided.");

            if (string.IsNullOrWhiteSpace(options.UserName))
                errors.Add("EmailProvider:UserName must be provided.");

            if (string.IsNullOrWhiteSpace(options.AppSecret))
                errors.Add("EmailProvider:AppSecret must be provided.");

            if (errors.Count > 0)
                return ValidateOptionsResult.Fail(errors);

            return ValidateOptionsResult.Success;
        }

        public ValidateOptionsResult Validate(
        string? name,
        EmailValidationOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            var errors = new List<string>();

            foreach (var domain in options.AllowedDomains)
            {
                if (string.IsNullOrWhiteSpace(domain) ||
                    domain.Contains('@') ||
                    domain.Contains('/') ||
                    domain.Contains(' '))
                {
                    errors.Add(
                        $"EmailValidation:AllowedDomains contains an invalid domain: '{domain}'.");
                }
            }

            return errors.Count > 0
                ? ValidateOptionsResult.Fail(errors)
                : ValidateOptionsResult.Success;
        }
    }
}
