using SBS_Flow.Domain.Enums;

namespace SBS_Flow.Application.ServiceOrders.DTOs
{
    public sealed record ServiceOrderDTO(
    Guid Id,
    string Number,
    Guid CustomerId,
    string CustomerName,
    string Description,
    string? Location,
    DateTimeOffset CreatedAt,
    DateTimeOffset? ScheduledAt,
    DateTimeOffset? CompletedAt,
    ServiceOrderStatus Status,
    decimal EstimatedAmount,
    decimal? FinalAmount);
}
