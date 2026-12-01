using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using SBS_Flow.Application;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Behaviors;
using SBS_Flow.Infrastructure;
using SBS_Flow.Infrastructure.Extensions;
using SBS_Flow.Web.Extensions;
using SBS_Flow.Web.Middleware;
using SBS_Flow.Web.OpenApi.Descriptors;
using SBS_Flow.Web.OpenApi.Transformers;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter()));

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter());
});

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();

    options.AddOperationTransformer<AuthOperationTransformer>();

    options.AddOperationTransformer<AntiforgeryOperationTransformer>();

}).TryAddEnumerable(
    ServiceDescriptor.Transient<IApiDescriptionProvider, OperationApiDescriptionProvider>());

builder.Services.AddApplication();

builder.Services.AddMediator(options =>
{
    options.Assemblies =
    [
        typeof(ApplicationAssemblyMarker)
    ];

    // Os handlers dependem de serviços Scoped,
    // especialmente o DbContext.
    options.ServiceLifetime = ServiceLifetime.Scoped;

    options.PipelineBehaviors =
    [
        typeof(ValidationBehavior<,>)
    ];
});

builder.Services.AddInfrastructure(builder.Configuration);

// Informações sobre os cookies de sessão, usadas pelo cliente.
builder.Services.AddSessionInfo();

// Problem Details
builder.Services.AddProblemDetails();

// Global exception handler
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Anti-forgery
builder.Services.AddAntiforgery()
    .AddOptions<AntiforgeryOptions>()
    .Configure<IOptions<SessionInfoOptions>>(
    (options, sessionInfo) =>
    {
        options.HeaderName = sessionInfo.Value.AntiForgeryCsrfToken;
        options.Cookie.Name = "SBSFlow.AntiForgery";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SameSite = SameSiteMode.Lax;
    });

// CORS
builder.Services.AddCors()
    .AddOptions<CorsOptions>()
    .Configure<IOptions<SessionInfoOptions>>(
        (options, sessionInfo) =>
        {
            var origins = builder.Configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? [];

            options.AddPolicy("ReactFrontend", policy =>
            {
                policy
                    .WithOrigins(origins)
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials()
                    .WithExposedHeaders(
                    sessionInfo.Value.AntiForgeryCsrfToken,
                    sessionInfo.Value.SessionCookieIssuedAt,
                    sessionInfo.Value.SessionCookieExpiresAt                    
                    );
            });
        });

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "SBS Flow API v1");
    });
}

app.UseExceptionHandler();

await app.InitializeDatabaseAsync();

app.UseHttpsRedirection();

app.UseCors("ReactFrontend");

app.UseDefaultFiles();

app.UseStaticFiles();

app.MapStaticAssets();

app.UseAuthentication();

app.UseAuthorization();

app.UseAntiforgery();

app.MapControllers();

app.MapFallbackToFile("index.html");

await app.RunAsync();
