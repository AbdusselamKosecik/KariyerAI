namespace KariyerAI.Application.Common.Interfaces;

public interface ICurrentUser
{
    Guid UserId { get; }
    string Name { get; }
    string Role { get; }
    bool IsAuthenticated { get; }
    bool IsAdmin { get; }
    bool IsCompany { get; }
}
