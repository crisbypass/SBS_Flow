namespace SBS_Flow.Application.Common.Results
{
    public sealed record PaginationParameters(
        Guid? Id,
        int Page = 1,
        int PageSize = 20);
}
