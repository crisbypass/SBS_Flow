using SBS_Flow.Infrastructure.Persistence.Context;
using SBS_Flow.Infrastructure.Security.Authentication.Identity;

namespace SBS_Flow.Infrastructure.Persistence.Initialization
{
    public static class DatabaseInitializer
    {
        public static async Task InitializeAsync(
            SBSFlowDbContext context,
            IdentitySeed identitySeed,
            CancellationToken cancellationToken = default)
        {
            await context.Database.EnsureCreatedAsync(cancellationToken);

            await identitySeed.InitializeAsync(cancellationToken);
        }
    }
}
