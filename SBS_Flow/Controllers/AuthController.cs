using Mediator;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SBS_Flow.Application.Abstractions.Security.Authentication;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Application.Features.Authentication.Commands.Identity.Login;
using SBS_Flow.Application.Features.Authentication.Commands.Identity.PasswordRecovery.ForgotPassword;
using SBS_Flow.Application.Features.Authentication.Commands.Identity.PasswordRecovery.ResetPassword;
using SBS_Flow.Application.Features.Authentication.Commands.Identity.RenewSession;
using SBS_Flow.Application.Features.Authentication.Commands.Jwt.CreateAccessToken;
using SBS_Flow.Application.Features.Authentication.DTOs;
using SBS_Flow.Web.Extensions;
using SBS_Flow.Web.Results;
using System.Security.Claims;

namespace SBS_Flow.Web.Controllers
{
    [ApiController]
    [Route("auth")]
    [Authorize(Policy = "CookieSession")]
    public sealed class AuthController(IMediator mediator, ISessionInfoProvider sessionProvider, ILogger<CustomersController> logger) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<Operation<SessionInfoDTO>> Login(
            [FromBody] LoginCommand command,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);

            if (result.Code == OperationResultCode.BadRequest)
            {
                return new(OperationResult<SessionInfoDTO>.BadRequest(
                    result.Errors!));
            }

            if (result.Code != OperationResultCode.Ok)
            {
                return new(OperationResult<SessionInfoDTO>.Unauthorized(
                    result.Message ?? "Credenciais inválidas."));
            }

            var sessionInfo = await HttpContext.SignInAndCreateIdentitySessionAsync(
                result.Data!,
                sessionProvider,
                cancellationToken);

            logger.LogInformation($"Login Efetuado -> {result.Data}");

            return new(OperationResult<SessionInfoDTO>.Ok(sessionInfo!));
        }

        [HttpPost("logout")]
        [RequireAntiforgeryToken]
        public async Task<Operation<Unit>> Logout(CancellationToken cancellationToken)
        {
            await HttpContext.SignOutSessionAsync(
                IdentityConstants.ApplicationScheme, cancellationToken);

            logger.LogInformation($"Logout Efetuado.");

            return new(OperationResult<Unit>.NoContent());
        }

        [HttpGet("session")]
        public async Task<Operation<SessionInfoDTO>> GetSession(CancellationToken cancellationToken)
        {
            var pending = await sessionProvider.CheckPendingAsync(cancellationToken);

            var isPersistent = pending?.IsPersistent;

            var result = await mediator.Send(
                new RenewSessionCommand(User, isPersistent!.Value), cancellationToken);

            var sessionInfo = await HttpContext.RenewIdentitySessionAsync(
                result.Data!, sessionProvider, cancellationToken);

            logger.LogInformation($"Renew Session Efetuado -> {result.Data}");

            return new(OperationResult<SessionInfoDTO>.Ok(sessionInfo!));
        }

        [RequireAntiforgeryToken]
        [HttpPost("token")]
        public async Task<Operation<AccessTokenDTO>> CreateToken(CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await mediator.Send(
                new CreateAccessTokenCommand(userId!),
                cancellationToken);

            logger.LogInformation($"Create Token Efetuado -> {result.Data}");

            return new(result);
        }

        [AllowAnonymous]
        [HttpPost("forgot-password")]
        public async Task<Operation<NoContent>> ForgotPassword(
            [FromBody] ForgotPasswordCommand command,
            CancellationToken cancellationToken)
        {
            await mediator.Send(command, cancellationToken);

            logger.LogInformation($"Forgot Password Efetuado.");

            return new(OperationResult<NoContent>.NoContent());
        }

        [AllowAnonymous]
        [HttpPost("reset-password")]
        public async Task<Operation<Unit>> ResetPassword(
            [FromBody] ResetPasswordCommand command,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(command, cancellationToken);

            logger.LogInformation($"Reset Password Efetuado.");

            return new(result);
        }
    }
}