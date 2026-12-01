using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace SBS_Flow.Web.OpenApi.Transformers
{
    public sealed class AntiforgeryOperationTransformer : IOpenApiOperationTransformer
    {
        public Task TransformAsync(
            OpenApiOperation operation,
            OpenApiOperationTransformerContext context,
            CancellationToken cancellationToken)
        {
            if (context.Description.HttpMethod!.Equals(
                    "POST",
                    StringComparison.OrdinalIgnoreCase) &&
                context.Description.RelativePath?.TrimStart('/').Equals(
                    "auth/token",
                    StringComparison.OrdinalIgnoreCase) == true)
            {
                operation.Parameters ??= [];

                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = "X-CSRF-TOKEN",
                    In = ParameterLocation.Header,
                    Description = "Antiforgery Request Token",
                    Required = true,
                    Schema = new OpenApiSchema
                    {
                        Type = JsonSchemaType.String
                    }
                });
            }

            return Task.CompletedTask;
        }
    }
}
