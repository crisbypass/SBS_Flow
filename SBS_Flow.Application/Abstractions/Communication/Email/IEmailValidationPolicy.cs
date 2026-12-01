namespace SBS_Flow.Application.Abstractions.Communication.Email
{
    public interface IEmailValidationPolicy
    {
        IReadOnlyCollection<string> AllowedDomains { get; }
    }
}
