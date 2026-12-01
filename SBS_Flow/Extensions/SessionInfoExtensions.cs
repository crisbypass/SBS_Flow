using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Infrastructure.Security.Authentication.Identity;
using SBS_Flow.Web.Filters;

namespace SBS_Flow.Web.Extensions
{
    public static class SessionInfoExtensions
    {
        public static IServiceCollection AddSessionInfo(
            this IServiceCollection services,
            Action<IServiceProvider, SessionInfoOptions> configure = null!)
        {
            var optionsBuilder = services.AddOptions<SessionInfoOptions>();

            if (configure is not null)
            {
                optionsBuilder.Configure<IServiceProvider>((options, sp) => configure(sp, options));
            }

            services.AddScoped<ISessionInfoProvider, IdentitySessionInfoProvider>();

            services.AddScoped<SessionInfoResultFilter>();

            services.AddTransient<IConfigureOptions<MvcOptions>, ConfigureSessionInfoOptions>();

            return services;
        }
    }
}
