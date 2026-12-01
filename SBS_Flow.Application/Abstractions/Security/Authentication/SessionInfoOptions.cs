namespace SBS_Flow.Application.Abstractions.Security.Authentication
{
    public sealed class SessionInfoOptions
    {
        public string AntiForgeryCsrfToken { get; set; } = "X-CSRF-TOKEN";
        public string SessionCookieIssuedAt { get; set; } = "X-SESSION-ISSUED-AT";
        public string SessionCookieExpiresAt { get; set; } = "X-SESSION-EXPIRES-AT";        
    }
}
