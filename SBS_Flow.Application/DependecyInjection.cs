
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace SBS_Flow.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddValidatorsFromAssemblyContaining<
                ApplicationAssemblyMarker>(
                ServiceLifetime.Transient);

            return services;
        }
    }
}
