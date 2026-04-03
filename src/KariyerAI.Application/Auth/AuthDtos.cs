using KariyerAI.Application.Companies;

namespace KariyerAI.Application.Auth;

public record AuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, CompanyDto Company);
