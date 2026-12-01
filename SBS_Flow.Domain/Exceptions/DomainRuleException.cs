namespace SBS_Flow.Domain.Exceptions
{
    public sealed class DomainRuleException(string message)
        : Exception(message)
    {
    }
}