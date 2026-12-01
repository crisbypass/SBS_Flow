using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using SBS_Flow.Application.Common.Results;

namespace SBS_Flow.Web.Results
{
    public sealed record OperationResponseMetadata(
        OperationResultCode Code,
        Type? ResponseType);
    public static class OperationResponses
    {
        public static IReadOnlyCollection<OperationResponseMetadata> Responses(Type tModel) =>
            [
            new(OperationResultCode.Ok, tModel),
            new(OperationResultCode.Created, tModel),
            new(OperationResultCode.NoContent, null),
            new(OperationResultCode.BadRequest, typeof(HttpValidationProblemDetails)),
            new(OperationResultCode.Unauthorized, typeof(ProblemDetails)),
            new(OperationResultCode.Forbidden, typeof(ProblemDetails)),
            new(OperationResultCode.NotFound, typeof(ProblemDetails)),
            new(OperationResultCode.Conflict, typeof(ProblemDetails))
            ];
    }
    public sealed class Operation<T>(
       OperationResult<T> result) : IActionResult
    {
        public OperationResultCode Code => _result.Code;
        public OperationResult<T> Result => _result;
        private readonly OperationResult<T> _result =
            result ?? throw new ArgumentNullException(nameof(result));
        public Task ExecuteResultAsync(ActionContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            var (statusCode, value) = _result.Code switch
            {
                OperationResultCode.Ok =>
                    (StatusCodes.Status200OK, (object?)_result.Data),

                OperationResultCode.Created =>
                    (StatusCodes.Status201Created, _result.Data),

                OperationResultCode.NoContent =>
                    (StatusCodes.Status204NoContent, null),

                OperationResultCode.BadRequest =>
                    (StatusCodes.Status400BadRequest,
                        new HttpValidationProblemDetails(
                            _result.Errors ?? new Dictionary<string, string[]>())
                        {
                            Detail = _result.Message
                        }),

                OperationResultCode.Unauthorized =>
                    (StatusCodes.Status401Unauthorized,
                        new ProblemDetails
                        {
                            Status = StatusCodes.Status401Unauthorized,
                            Title = _result.Message ?? "Não autenticado"
                        }),

                OperationResultCode.Forbidden =>
                    (StatusCodes.Status403Forbidden,
                        new ProblemDetails
                        {
                            Status = StatusCodes.Status403Forbidden,
                            Title = _result.Message ?? "Acesso não permitido"
                        }),

                OperationResultCode.NotFound =>
                    (StatusCodes.Status404NotFound,
                        new ProblemDetails
                        {
                            Status = StatusCodes.Status404NotFound,
                            Title = _result.Message ?? "Recurso não encontrado"
                        }),

                OperationResultCode.Conflict =>
                    (StatusCodes.Status409Conflict,
                        new ProblemDetails
                        {
                            Status = StatusCodes.Status409Conflict,
                            Title = _result.Message ?? "Conflito na operação"
                        }),

                _ => throw new ArgumentOutOfRangeException(
                    nameof(_result.Code),
                    _result.Code,
                    "Código não suportado.")
            };

            if (_result.Code == OperationResultCode.Created &&
                !string.IsNullOrWhiteSpace(_result.Location))
            {
                context.HttpContext.Response.Headers.Location =
                    _result.Location;
            }

            var objectResult = new ObjectResult(value)
            {
                StatusCode = statusCode
            };

            var executor = context.HttpContext.RequestServices
                .GetRequiredService<IActionResultExecutor<ObjectResult>>();

            return executor.ExecuteAsync(context, objectResult);
        }
    }
}
