namespace SBS_Flow.Application.ServiceExpenses.DTOs
{
    public sealed record ServiceExpenseDTO(
    Guid Id,
    Guid ServiceOrderId,
    string Description,
    string Category,
    decimal Amount,
    DateTimeOffset IncurredAt);
}
