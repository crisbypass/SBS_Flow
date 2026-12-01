using SBS_Flow.Application.Behaviors;

namespace SBS_Flow.Application.Common.Results
{
    public sealed record OperationResult<T> : IValidationFailureResponse<OperationResult<T>>
    {
        public OperationResultCode Code { get; }
        public T? Data { get; }
        public IReadOnlyDictionary<string, string[]>? Errors { get; }
        public string? Message { get; }
        public string? Location { get; init; }

        private OperationResult(
            OperationResultCode code,
            T? data = default,
            IReadOnlyDictionary<string, string[]>? errors = null,
            string? message = null,
            string? location = null)
        {
            Code = code;
            Data = data;
            Errors = errors;
            Message = message;
            Location = location;
        }

        public static OperationResult<T> Ok(T data) =>
            new(OperationResultCode.Ok, data);

        public static OperationResult<T> Created(
            T data,
            string? location = null) =>
            new(OperationResultCode.Created, data, location: location);

        public static OperationResult<T> BadRequest(
            IReadOnlyDictionary<string, string[]> errors) =>
            new(OperationResultCode.BadRequest, errors: errors);

        public static OperationResult<T> NotFound(string? message = null) =>
            new(OperationResultCode.NotFound, message: message);

        public static OperationResult<T> Conflict(string? message = null) =>
            new(OperationResultCode.Conflict, message: message);

        public static OperationResult<T> NoContent() =>
            new(OperationResultCode.NoContent);

        public static OperationResult<T> Unauthorized(string message) =>
            new(OperationResultCode.Unauthorized, message: message);

        public static OperationResult<T> Forbidden(string message) =>
            new(OperationResultCode.Forbidden, message: message);
    }
}
