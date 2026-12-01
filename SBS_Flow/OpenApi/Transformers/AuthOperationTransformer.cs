using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace SBS_Flow.Web.OpenApi.Transformers
{
    public sealed class AuthOperationTransformer : IOpenApiOperationTransformer
    {
        public Task TransformAsync(
            OpenApiOperation operation,
            OpenApiOperationTransformerContext context,
            CancellationToken cancellationToken)
        {
            var metadata =
                context.Description.ActionDescriptor.EndpointMetadata;

            var hasAuthorize =
                metadata.OfType<IAuthorizeData>().Any();

            var hasAllowAnonymous =
                metadata.OfType<IAllowAnonymous>().Any();

            // Documenta Bearer somente nas operações protegidas
            // explicitamente por [Authorize].
            if (hasAuthorize && !hasAllowAnonymous)
            {
                operation.Security ??= [];

                operation.Security.Add(
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference(
                            "Bearer",
                            context.Document)] = []
                    });

                AddResponse(
                    operation,
                    "401",
                    "Não autenticado - token ausente ou inválido.");

                AddResponse(
                    operation,
                    "403",
                    "Acesso negado - usuário sem permissão.");
            }

            var httpMethod =
                context.Description.HttpMethod?.ToUpperInvariant();

            if (httpMethod is "POST" or "PUT" or "PATCH")
            {
                AddResponse(
                    operation,
                    "400",
                    "Requisição inválida ou falha na validação dos dados.");
            }

            AddResponse(
                operation,
                "500",
                "Erro interno no servidor.");

            return Task.CompletedTask;
        }

        private static void AddResponse(
            OpenApiOperation operation,
            string statusCode,
            string description)
        {
            operation.Responses ??= [];

            operation.Responses.TryAdd(
                statusCode,
                new OpenApiResponse
                {
                    Description = description
                });
        }
    }
}
