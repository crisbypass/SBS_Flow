namespace SBS_Flow.Application.Abstractions.Security.Authentication
{
    public interface IPasswordResetLinkBuilder
    {
        string Build(string token);
    }
}