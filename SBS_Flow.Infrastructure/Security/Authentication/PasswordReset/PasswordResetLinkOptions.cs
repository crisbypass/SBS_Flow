namespace SBS_Flow.Infrastructure.Security.Authentication.PasswordReset
{
    public sealed class PasswordResetLinkOptions
    {
        public const string SectionName = "PasswordResetLink";
        public string BaseUrl { get; set; } = string.Empty;
        public string Path { get; set; } = "/reset-password";
    }
}
