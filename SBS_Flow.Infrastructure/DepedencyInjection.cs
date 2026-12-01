using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SBS_Flow.Application.Abstractions.Persistence;
using SBS_Flow.Infrastructure.Persistence.Context;
using SBS_Flow.Infrastructure.Persistence.Repositories;
using SBS_Flow.Infrastructure.Security.Authentication.Identity;
using SBS_Flow.Infrastructure.Security.Authentication.Jwt;

namespace SBS_Flow.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Persistence configuration

            var databaseName = configuration.GetConnectionString("InMemoryConnection") ?? "SBS_Flow";

            services.AddDbContext<SBSFlowDbContext>(options =>
                options.UseInMemoryDatabase(databaseName));

            services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));

            services.AddScoped<IUnitOfWork, EfUnitOfWork>();

            // ASP.NET Core Identity

            services.SetIdentity();

            // Authentication Jwt

            services.SetJwtBearer();

            return services;
        }
    }
}
