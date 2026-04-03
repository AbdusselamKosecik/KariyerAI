using KariyerAI.Domain.Entities;

namespace KariyerAI.Application.Common.Interfaces;

public interface ITokenService
{
    string GenerateAccessToken(Company company);
    string GenerateAdminAccessToken(AdminUser admin);
    string GenerateRefreshToken();
    Guid? GetUserIdFromToken(string token);
}
