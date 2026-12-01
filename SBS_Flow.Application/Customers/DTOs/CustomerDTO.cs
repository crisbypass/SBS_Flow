namespace SBS_Flow.Application.Customers.DTOs
{
    public sealed record CustomerDTO(
    Guid Id,
    string Name,
    string? Phone,
    string? Email,
    DateTimeOffset CreatedAt);
}
