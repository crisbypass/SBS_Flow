namespace SBS_Flow.Infrastructure.Communication.Email
{
    public sealed class EmailValidationOptions
    {
        public const string SectionName = "EmailValidation";
        public string[] AllowedDomains { get; set; } = [];
    }
}
