using Microsoft.Extensions.Options;
using SBS_Flow.Application.Abstractions.Communication.Email;

namespace SBS_Flow.Infrastructure.Communication.Email
{
    public sealed class EmailValidationPolicy(IOptions<EmailValidationOptions> options)
        : IEmailValidationPolicy
    {
        public IReadOnlyCollection<string> AllowedDomains => options.Value.AllowedDomains;
    }
}
