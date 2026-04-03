using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Application.Companies;
using KariyerAI.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Auth.Commands;

public record RefreshTokenCommand(string RefreshToken) : IRequest<AuthResponse>;

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly ITokenService _tokenService;

    public RefreshTokenCommandHandler(
        IApplicationDbContext context,
        ITokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var existingToken = await _context.RefreshTokens
            .FirstOrDefaultAsync(r => r.Token == request.RefreshToken, cancellationToken)
            ?? throw new UnauthorizedAccessException("errors.auth_invalid_refresh_token");

        if (!existingToken.IsActive)
            throw new UnauthorizedAccessException("errors.auth_refresh_token_expired");

        existingToken.RevokedAt = DateTime.UtcNow;

        var newRefreshTokenValue = _tokenService.GenerateRefreshToken();
        existingToken.ReplacedByToken = newRefreshTokenValue;

        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Id == existingToken.UserId, cancellationToken)
            ?? throw new UnauthorizedAccessException("errors.auth_invalid_refresh_token");

        var accessToken = _tokenService.GenerateAccessToken(company);

        _context.RefreshTokens.Add(new RefreshToken
        {
            Id = Guid.CreateVersion7(),
            UserId = company.Id,
            UserType = "company",
            Token = newRefreshTokenValue,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await _context.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            accessToken,
            newRefreshTokenValue,
            DateTime.UtcNow.AddDays(7),
            company.Adapt<CompanyDto>());
    }
}

public class RefreshTokenMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Company, CompanyDto>();
    }
}
