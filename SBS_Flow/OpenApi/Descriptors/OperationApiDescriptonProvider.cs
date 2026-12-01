using ICSharpCode.Decompiler;
using ICSharpCode.Decompiler.CSharp;
using Mediator;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Options;
using SBS_Flow.Application.Common.Results;
using SBS_Flow.Web.Results;
using System.Reflection.Metadata.Ecma335;
using System.Text.RegularExpressions;

namespace SBS_Flow.Web.OpenApi.Descriptors
{
    /// <summary>
    /// Adds OpenAPI response metadata for controller actions that return Operation<T> responses.
    /// </summary>
    /// <remarks>Adds metadata for each OperationResultCode and a generic HTTP 500 ProblemDetails
    /// response.</remarks>
    /// <param name="modelMetadataProvider">Provides model metadata for response types.</param>
    /// <param name="mvcOptions">Provides MVC options used to determine supported response formatters.</param>
    /// <remarks>
    /// Após investigar a metainformação do Open API, no endpoint /openapi/v1.json,
    /// é possível gerar automaticamente os artefatos para o front,
    /// com uma ferramenta como o Orval. No projeto do front, seria possível executar
    /// por exemplo: npx orval --config ./orval.config.ts
    /// depois testar normalmente após npm run build.
    /// </remarks>
    public sealed class OperationApiDescriptionProvider(
    IModelMetadataProvider modelMetadataProvider,
    IOptions<MvcOptions> mvcOptions) : IApiDescriptionProvider
    {
        private static readonly HashSet<Type> NonMappableResponseTypes =
        [
            typeof(Unit)
        ];

        private readonly IEnumerable<IApiResponseTypeMetadataProvider> _formatters =
            mvcOptions.Value.OutputFormatters
                .OfType<IApiResponseTypeMetadataProvider>();

        public int Order => 0;

        public void OnProvidersExecuting(ApiDescriptionProviderContext context)
        {
        }

        public void OnProvidersExecuted(ApiDescriptionProviderContext context)
        {
            foreach (var description in context.Results)
            {
                if (description.ActionDescriptor is not ControllerActionDescriptor action)
                    continue;

                var returnType = UnwrapReturnType(action.MethodInfo.ReturnType);

                if (!returnType.IsGenericType ||
                    returnType.GetGenericTypeDefinition() != typeof(Operation<>))
                    continue;

                var modelType = returnType.GetGenericArguments()[0];

                var method = action.MethodInfo;

                var decompiler = new CSharpDecompiler(
                    method.Module.FullyQualifiedName,
                    new DecompilerSettings());

                var handle = MetadataTokens.EntityHandle(method.MetadataToken);
                var source = decompiler.DecompileAsString(handle);

                var responses = OperationResponses.Responses(modelType);

                var missingCodes = Enum.GetValues<OperationResultCode>()
                    .Except(responses.Select(x => x.Code))
                    .ToArray();

                if (missingCodes.Length > 0)
                {
                    throw new NotImplementedException(
                        $"Missing response metadata for: {string.Join(", ", missingCodes)}.");
                }

                var hasExplicitSuccessMetadata =
                    HasExplicitSuccessResponseMetadata(action);

                var successCodes = hasExplicitSuccessMetadata
                    ? []
                    : OperationKindClassifier.GetSuccessCodes(
                        action,
                        description.HttpMethod!,
                        modelType,
                        source);

                if (!hasExplicitSuccessMetadata)
                    RemoveSuccessResponses(description);

                foreach (var response in responses)
                {
                    if (IsSuccessCode(response.Code))
                    {
                        if (hasExplicitSuccessMetadata ||
                            !successCodes.Contains(response.Code))
                            continue;
                    }

                    AddResponse(
                        description,
                        response.ResponseType,
                        (int)response.Code);
                }

                AddResponse(
                    description,
                    typeof(ProblemDetails),
                    StatusCodes.Status500InternalServerError);
            }
        }

        private static Type UnwrapReturnType(Type returnType)
        {
            if (returnType.IsGenericType &&
                (returnType.GetGenericTypeDefinition() == typeof(Task<>) ||
                 returnType.GetGenericTypeDefinition() == typeof(ValueTask<>)))
            {
                return returnType.GetGenericArguments()[0];
            }

            return returnType;
        }

        private static bool HasExplicitSuccessResponseMetadata(
            ControllerActionDescriptor action)
        {
            return action.FilterDescriptors
                .Select(x => x.Filter)
                .OfType<ProducesResponseTypeAttribute>()
                .Any(x => x.StatusCode is >= 200 and < 300);
        }

        private static bool IsSuccessCode(OperationResultCode code)
        {
            return code is
                OperationResultCode.Ok or
                OperationResultCode.Created or
                OperationResultCode.NoContent;
        }

        private static void RemoveSuccessResponses(ApiDescription description)
        {
            for (var i = description.SupportedResponseTypes.Count - 1; i >= 0; i--)
            {
                if (description.SupportedResponseTypes[i].StatusCode is >= 200 and < 300)
                    description.SupportedResponseTypes.RemoveAt(i);
            }
        }

        private void AddResponse(
            ApiDescription description,
            Type? responseType,
            int statusCode)
        {
            if (description.SupportedResponseTypes.Any(x => x.StatusCode == statusCode))
                return;

            var hasResponseBody =
                responseType is not null &&
                !NonMappableResponseTypes.Contains(responseType);

            var response = new ApiResponseType
            {
                Type = hasResponseBody ? responseType : null,
                StatusCode = statusCode,
                ModelMetadata = hasResponseBody
                    ? modelMetadataProvider.GetMetadataForType(responseType!)
                    : null
            };

            if (hasResponseBody)
            {
                foreach (var formatter in _formatters)
                {
                    var contentTypes = formatter.GetSupportedContentTypes(
                        contentType: null,
                        objectType: responseType!);

                    if (contentTypes is null)
                        continue;

                    foreach (var contentType in contentTypes)
                    {
                        response.ApiResponseFormats.Add(new ApiResponseFormat
                        {
                            Formatter = (IOutputFormatter)formatter,
                            MediaType = contentType
                        });
                    }
                }
            }

            description.SupportedResponseTypes.Add(response);
        }
    }

    public static class OperationKindClassifier
    {
        private static readonly OperationResultCode[] SuccessCodes =
        [
            OperationResultCode.Ok,
        OperationResultCode.Created,
        OperationResultCode.NoContent
        ];

        public static HashSet<OperationResultCode> GetSuccessCodes(
            ControllerActionDescriptor action,
            string httpMethod,
            Type modelType,
            string source)
        {
            var typeName = GetTypeName(modelType);
            var compactSource = Regex.Replace(source, @"\s+", "");

            if (!compactSource.Contains(
                    $"Operation<{typeName}>",
                    StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    $"Unexpected return type in action '{action.DisplayName}'.");
            }

            var explicitCodes = SuccessCodes
                .Where(code =>
                    compactSource.Contains(
                        @$"returnnewOperation<{typeName}>
                    (OperationResult<{typeName}>.{code}(",
                        StringComparison.Ordinal))
                .ToHashSet();

            if (explicitCodes.Count > 0)
                return explicitCodes;

            var isCreateCommand =
                action.MethodInfo.Name.Contains(
                    "Create",
                    StringComparison.OrdinalIgnoreCase) &&
                string.Equals(
                    httpMethod,
                    "POST",
                    StringComparison.OrdinalIgnoreCase) &&
                action.MethodInfo.GetParameters().Any(parameter =>
                    parameter.ParameterType.Name.EndsWith(
                        "Command",
                        StringComparison.Ordinal));

            return
            [
                isCreateCommand
                ? OperationResultCode.Created
                : OperationResultCode.Ok
            ];
        }

        private static string GetTypeName(Type type)
        {
            if (!type.IsGenericType)
                return type.Name;

            var name = type.Name;
            var genericIndex = name.IndexOf('`');

            if (genericIndex >= 0)
                name = name[..genericIndex];

            var arguments = type.GetGenericArguments();

            return $"{name}<{string.Join(", ", arguments.Select(GetTypeName))}>";
        }
    }

}

