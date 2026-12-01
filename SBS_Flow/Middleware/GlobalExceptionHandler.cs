using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SBS_Flow.Domain.Exceptions;

namespace SBS_Flow.Web.Middleware
{
    public sealed class GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
        : IExceptionHandler
    {
        public async ValueTask<bool> TryHandleAsync(
            HttpContext httpContext,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var problem = exception switch
            {
                DomainRuleException =>
                    new ProblemDetails
                    {
                        Status = StatusCodes.Status422UnprocessableEntity,
                        Title = "Regra de negócio violada",
                        Detail = "A operação não pôde ser realizada."
                    },

                _ => new ProblemDetails
                {
                    Status = StatusCodes.Status500InternalServerError,
                    Title = "Erro interno",
                    Detail = "Ocorreu um erro inesperado. Tente novamente mais tarde. Se o erro persistir, entre em contato com o administrador do sistema."
                }
            };

            if (problem.Status == StatusCodes.Status500InternalServerError)
            {
                logger.LogError(
                    exception,
                    "Erro não tratado durante a requisição. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);
            }
            else
            {
                logger.LogWarning(
                    exception,
                    "Regra de negócio violada durante a requisição. TraceId: {TraceId}",
                    httpContext.TraceIdentifier);
            }

            problem.Instance = httpContext.Request.Path;

            httpContext.Response.StatusCode = problem.Status!.Value;

            await httpContext.Response.WriteAsJsonAsync(
                problem,
                cancellationToken);

            return true;
        }
    }
}
