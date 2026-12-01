using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Infrastructure.Security.Cryptography;

namespace SBS_Flow.Infrastructure.Security.Authentication.Jwt
{
    public static class JwtBearerConfiguration
    {
        public static IServiceCollection SetJwtBearer(
            this IServiceCollection services)
        {
            services.AddOptions<JwkOptions>()
                .BindConfiguration(JwkOptions.SectionName)
                .ValidateOnStart();

            // Vamos manter o par de chaves correspondentes ativo, ao longo do tempo de vida da aplicação.
            // O provedor precisa ficará assim, para manter a consistência de emissão e validação de tokens. 
            services.AddSingleton<IJsonWebKeyProvider, JsonWebKeyProvider>();

            services.AddScoped<IJwtSigningManager, JwtSigningManager>();

            services
                .AddAuthentication()
                .AddJwtBearer();

            services
                .AddOptions<JwtBearerOptions>(
                JwtBearerDefaults.AuthenticationScheme)
                .Configure<IOptions<JwkOptions>, IJsonWebKeyProvider>(
                (options, jwkOptions, keyProvider) =>
                {
                    var jwk = jwkOptions.Value;

                    options.MapInboundClaims = false;

                    options.TokenValidationParameters =
                        new TokenValidationParameters
                        {
                            ValidateIssuer = true,
                            ValidIssuer = jwk.Issuer,

                            ValidateAudience = true,
                            ValidAudience = jwk.Audience,

                            ValidateIssuerSigningKey = true,
                            IssuerSigningKey = keyProvider.GetValidationKey(),

                            ValidateLifetime = true,
                            RequireExpirationTime = true,
                            RequireSignedTokens = true,

                            ValidAlgorithms =
                            [
                                SecurityAlgorithms.EcdsaSha256
                            ],

                            ClockSkew = TimeSpan.Zero
                        };
                });

            services.AddScoped<IAccessTokenService, IdentityAccessTokenService>();

            services.AddAuthorizationBuilder()
                .AddPolicy("BearerToken", policy =>
                {
                    policy.AuthenticationSchemes.Add(JwtBearerDefaults.AuthenticationScheme);
                    policy.RequireAuthenticatedUser();
                });

            return services;
        }
    }
}