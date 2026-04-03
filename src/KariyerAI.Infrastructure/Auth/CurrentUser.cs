using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using KariyerAI.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;

namespace KariyerAI.Infrastructure.Auth;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public bool IsAuthenticated => _httpContextAccessor.HttpContext?.User.Identity?.IsAuthenticated ?? false;

    public Guid UserId
    {
        get
        {
            var claim = _httpContextAccessor.HttpContext?.User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
                     ?? _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return claim != null ? Guid.Parse(claim) : Guid.Empty;
        }
    }

    public string Name => _httpContextAccessor.HttpContext?.User.FindFirst("name")?.Value ?? string.Empty;

    public string Role => _httpContextAccessor.HttpContext?.User.FindFirst("role")?.Value ?? string.Empty;

    public bool IsAdmin => Role == "admin";

    public bool IsCompany => Role == "company";
}
