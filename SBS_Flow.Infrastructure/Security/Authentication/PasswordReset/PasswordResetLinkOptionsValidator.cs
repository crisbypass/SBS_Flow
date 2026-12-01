using Microsoft.Extensions.Options;

namespace SBS_Flow.Infrastructure.Security.Authentication.PasswordReset
{
    public sealed class PasswordResetLinkOptionsValidator
    : IValidateOptions<PasswordResetLinkOptions>
    {
        public ValidateOptionsResult Validate(
            string? name,
            PasswordResetLinkOptions options)
        {
            ArgumentNullException.ThrowIfNull(options);

            var errors = new List<string>();

            if (!Uri.TryCreate(
                    options.BaseUrl,
                    UriKind.Absolute,
                    out var uri)
                || (uri.Scheme != Uri.UriSchemeHttp
                    && uri.Scheme != Uri.UriSchemeHttps))
            {
                errors.Add(
                    "PasswordResetLink:BaseUrl must be a valid HTTP or HTTPS URL.");
            }

            if (string.IsNullOrWhiteSpace(options.Path)
                || !options.Path.StartsWith('/'))
            {
                errors.Add(
                    "PasswordResetLink:Path must be an absolute application path.");
            }

            return errors.Count > 0
                ? ValidateOptionsResult.Fail(errors)
                : ValidateOptionsResult.Success;
        }
    }
}
