using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SBS_Flow.Application.Abstractions.Communication.Email;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Infrastructure.Communication.Email;
using SBS_Flow.Infrastructure.Persistence.Context;
using SBS_Flow.Infrastructure.Security.Authentication.PasswordReset;

namespace SBS_Flow.Infrastructure.Security.Authentication.Identity
{
    public static class IdentityConfiguration
    {
        public static IServiceCollection SetIdentity(
            this IServiceCollection services)
        {
            services
               .AddIdentityCore<AppUser>()
               .AddRoles<AppRole>()
               .AddEntityFrameworkStores<SBSFlowDbContext>()
               .AddSignInManager()
               .AddDefaultTokenProviders();

            services.AddSingleton<IValidateOptions<IdentitySeedOptions>, IdentitySeedOptionsValidator>();

            services.AddOptions<IdentitySeedOptions>()
                .BindConfiguration(IdentitySeedOptions.SectionName)
                .ValidateOnStart();

            services.AddScoped<IdentitySeed>();

            services.AddSingleton<IValidateOptions<EmailProviderOptions>, EmailOptionsValidator>();

            services.AddSingleton<IEmailValidationPolicy, EmailValidationPolicy>();

            services.AddOptions<EmailProviderOptions>()
                .BindConfiguration(EmailProviderOptions.SectionName)
                .ValidateOnStart();

            services.AddOptions<EmailValidationOptions>()
                .BindConfiguration(EmailValidationOptions.SectionName)
                .ValidateOnStart();

            services.AddTransient<IEmailSender, MailKitEmailSender>();

            services.AddScoped<IPasswordResetTokenService, IdentityPasswordResetTokenService>();

            services.AddSingleton<IValidateOptions<PasswordResetLinkOptions>, PasswordResetLinkOptionsValidator>();

            services.AddOptions<PasswordResetLinkOptions>()
                .BindConfiguration(PasswordResetLinkOptions.SectionName)
                .ValidateOnStart();

            services.AddSingleton<IPasswordResetLinkBuilder, ConfiguredPasswordResetLinkBuilder>();

            services.AddScoped<IUserAuthenticationService, IdentityUserAuthenticationService>();

            services
                .AddAuthentication()
                .AddCookie(IdentityConstants.ApplicationScheme);

            services
                .AddOptions<CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme)
                .Configure<IOptions<IdentitySeedOptions>>((options, identityOptions) =>
                {
                    options.Cookie.Name = "SBSFlow.Auth";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                    options.Cookie.SameSite = SameSiteMode.Lax;
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(
                        identityOptions.Value.SessionCookieLifetimeMinutes);
                    options.SlidingExpiration = true;

                    options.Events.OnSignedIn = context =>
                    {
                        var provider = context.HttpContext.RequestServices
                        .GetRequiredService<ISessionInfoProvider>();

                        return provider.SetPendingAsync(new(
                            context.Principal!,
                            context.Properties.IssuedUtc!.Value,
                            context.Properties.ExpiresUtc!.Value,
                            context.Properties.IsPersistent
                            ));
                    };

                    options.Events.OnCheckSlidingExpiration = context =>
                    {
                        var properties = context.Properties;

                        if (context.Principal is not { Identity.IsAuthenticated: true } ||
                            properties.IssuedUtc is not { } issuedAt ||
                            properties.ExpiresUtc is not { } expiresAt)
                        {
                            return Task.CompletedTask;
                        }

                        if (context.ShouldRenew)
                        {
                            var duration = expiresAt - issuedAt;

                            issuedAt = (context.Options.TimeProvider ?? TimeProvider.System).GetUtcNow();

                            expiresAt = issuedAt + duration;
                        }

                        var provider = context.HttpContext.RequestServices
                        .GetRequiredService<ISessionInfoProvider>();

                        return provider.SetPendingAsync(new(
                            context.Principal,
                            issuedAt,
                            expiresAt,
                            properties.IsPersistent
                            ));
                    };

                    options.Events.OnRedirectToLogin = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;

                        return Task.CompletedTask;
                    };

                    options.Events.OnRedirectToAccessDenied = context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;

                        return Task.CompletedTask;
                    };
                });

            services.AddAuthorizationBuilder()
                .AddPolicy("CookieSession", policy =>
                {
                    policy.AuthenticationSchemes.Add(IdentityConstants.ApplicationScheme);
                    policy.RequireAuthenticatedUser();
                });

            return services;
        }
    }
}
