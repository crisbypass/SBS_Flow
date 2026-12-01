namespace SBS_Flow.Application.Exceptions
{
    public sealed class NotFoundException(string message)
    : Exception(message);
}
