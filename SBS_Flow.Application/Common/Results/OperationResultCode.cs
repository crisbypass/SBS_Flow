using System.Net;

namespace SBS_Flow.Application.Common.Results
{
    public enum OperationResultCode
    {
        Ok = HttpStatusCode.OK,
        Unauthorized = HttpStatusCode.Unauthorized,
        Created = HttpStatusCode.Created,
        BadRequest = HttpStatusCode.BadRequest,
        Forbidden = HttpStatusCode.Forbidden,
        NotFound = HttpStatusCode.NotFound,
        Conflict = HttpStatusCode.Conflict,
        NoContent = HttpStatusCode.NoContent
    }
}
