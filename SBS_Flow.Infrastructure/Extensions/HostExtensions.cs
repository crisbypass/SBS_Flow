using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SBS_Flow.Infrastructure.Persistence.Context;
using SBS_Flow.Infrastructure.Persistence.Initialization;
using SBS_Flow.Infrastructure.Security.Authentication.Identity;

namespace SBS_Flow.Infrastructure.Extensions
{
    public static class HostExtensions
    {
        public static async Task InitializeDatabaseAsync(
        this IHost host)
        {
            await using var scope = host.Services.CreateAsyncScope();

            var context = scope.ServiceProvider.GetRequiredService<SBSFlowDbContext>();

            var identitySeed = scope.ServiceProvider.GetRequiredService<IdentitySeed>();

            await DatabaseInitializer.InitializeAsync(context, identitySeed);
        }
    }
}
