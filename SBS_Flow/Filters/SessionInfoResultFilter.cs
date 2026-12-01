using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Http.Features.Authentication;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Features.Authentication.DTOs;
using SBS_Flow.Web.Results;
using System.Globalization;

namespace SBS_Flow.Web.Filters
{
    public sealed class SessionInfoResultFilter : IAsyncResultFilter
    {
        private readonly SessionInfoOptions _sessionInfoOptions;
        private readonly ISessionInfoProvider _sessionInfoProvider;
        private readonly IAntiforgery _antiforgery;

        public SessionInfoResultFilter(
            ISessionInfoProvider sessionInfoProvider,
            IOptions<SessionInfoOptions> sessionInfoOptions,
            IAntiforgery antiforgery)
        {
            ArgumentNullException.ThrowIfNull(sessionInfoOptions);

            _sessionInfoOptions = sessionInfoOptions.Value;
            _sessionInfoProvider = sessionInfoProvider;
            _antiforgery = antiforgery;
        }

        public async Task OnResultExecutionAsync(
            ResultExecutingContext context,
            ResultExecutionDelegate next)
        {
            await OnResultExecutingCoreAsync(context);

            await next();
        }
        private async Task OnResultExecutingCoreAsync(
        ResultExecutingContext context)
        {
            var cancellationToken = context.HttpContext.RequestAborted;

            var pending = await _sessionInfoProvider.CheckPendingAsync(cancellationToken);

            if (pending is null)
                return;

            if (pending.Principal.Identity is not { IsAuthenticated: true })
                return;

            var features = new FeatureCollection();

            foreach (var feature in context.HttpContext.Features)
            {
                features[feature.Key] = feature.Value;
            }

            features.Set<IHttpAuthenticationFeature>(
                new HttpAuthenticationFeature
                {
                    User = pending.Principal
                });

            var httpContext = new DefaultHttpContext(features);

            string csrfToken = _antiforgery.GetAndStoreTokens(httpContext).RequestToken ?? string.Empty;

            context.HttpContext.Response.Headers[_sessionInfoOptions.AntiForgeryCsrfToken] = csrfToken;

            context.HttpContext.Response.Headers[_sessionInfoOptions.SessionCookieIssuedAt] =
                pending.IssuedAt.ToString("O", CultureInfo.InvariantCulture);

            context.HttpContext.Response.Headers[_sessionInfoOptions.SessionCookieExpiresAt] =
                pending.ExpiresAt.ToString("O", CultureInfo.InvariantCulture);

            if (context.Result is not Operation<SessionInfoDTO>
                {
                    Code: OperationResultCode.Ok
                })
            {
                return;
            }

            var operation = context.Result as Operation<SessionInfoDTO>;
            var result = operation?.Result;
            var bearerToken = result?.Data?.JwtBearerToken;

            var value = await _sessionInfoProvider.TakeAsync(csrfToken, bearerToken!, cancellationToken);

            context.Result = new Operation<SessionInfoDTO>(OperationResult<SessionInfoDTO>.Ok(value));
        }
    }
}
