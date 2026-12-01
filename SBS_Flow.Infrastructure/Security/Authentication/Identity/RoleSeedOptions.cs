namespace SBS_Flow.Infrastructure.Security.Authentication.Identity
{
    public sealed class RoleSeedOptions
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<ClaimSeedOptions> Claims { get; set; } = [];
    }
}
