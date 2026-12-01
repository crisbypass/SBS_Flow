namespace SBS_Flow.Infrastructure.Security.Authentication.Identity
{
    public sealed class IdentitySeedOptions
    {
        public const string SectionName = "Identity";

        public int SessionCookieLifetimeMinutes { get; set; } = 30;
        public List<UserSeedOptions> Users { get; set; } = [];
        public List<RoleSeedOptions> Roles { get; set; } = [];
    }
}
