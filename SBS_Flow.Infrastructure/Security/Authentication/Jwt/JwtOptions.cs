
namespace SBS_Flow.Infrastructure.Security.Authentication.Jwt
{
    public sealed class JwkOptions
    {
        public const string SectionName = "Jwk";

        public string Issuer { get; set; } = string.Empty;

        public string Audience { get; set; } = string.Empty;

        public int AccessTokenLifetimeMinutes { get; set; } = 5;

        public SigningKeyOptions SigningKey { get; set; } = new();
    }

    public sealed class SigningKeyOptions
    {
        public string Kty { get; set; } = string.Empty;

        public string Crv { get; set; } = string.Empty;

        public string X { get; set; } = string.Empty;

        public string Y { get; set; } = string.Empty;

        public string D { get; set; } = string.Empty;

        public string Kid { get; set; } = string.Empty;

        public string Alg { get; set; } = string.Empty;

        public string Use { get; set; } = string.Empty;
    }
}
