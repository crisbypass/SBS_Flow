using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;
using SBS_Flow.Application.Abstractions.Security.Authentication;

namespace SBS_Flow.Infrastructure.Security.Authentication.PasswordReset
{
    public sealed class ConfiguredPasswordResetLinkBuilder
    : IPasswordResetLinkBuilder
    {
        private readonly PasswordResetLinkOptions _options;

        public ConfiguredPasswordResetLinkBuilder(
            IOptions<PasswordResetLinkOptions> options)
        {
            ArgumentNullException.ThrowIfNull(options);

            _options = options.Value;
        }

        public string Build(string token)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(token);

            var baseUrl = _options.BaseUrl.TrimEnd('/');
            var path = _options.Path.Trim('/');

            var resetUrl = $"{baseUrl}/{path}";

            return QueryHelpers.AddQueryString(
                resetUrl,
                new Dictionary<string, string?>
                {
                    ["token"] = token
                });
        }
    }
}
