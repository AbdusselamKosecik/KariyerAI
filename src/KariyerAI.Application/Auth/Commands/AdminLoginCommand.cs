using FluentValidation;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Auth.Commands;

public record AdminLoginCommand(string Email, string Password) : IRequest<AdminAuthResponse>;

public record AdminAuthResponse(string AccessToken, string RefreshToken, DateTime ExpiresAt, AdminUserDto Admin);

public record AdminUserDto(Guid Id, string Email, string FullName, DateTime? LastLoginAt);

public class AdminLoginCommandValidator : AbstractValidator<AdminLoginCommand>
{
    public AdminLoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
    }
}

public class AdminLoginCommandHandler : IRequestHandler<AdminLoginCommand, AdminAuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public AdminLoginCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AdminAuthResponse> Handle(AdminLoginCommand request, CancellationToken cancellationToken)
    {
        var admin = await _context.AdminUsers
            .FirstOrDefaultAsync(a => a.Email == request.Email && a.IsActive, cancellationToken)
            ?? throw new UnauthorizedAccessException("errors.auth_invalid_credentials");

        if (!_passwordHasher.VerifyPassword(request.Password, admin.PasswordHash))
            throw new UnauthorizedAccessException("errors.auth_invalid_credentials");

        admin.LastLoginAt = DateTime.UtcNow;

        var accessToken = _tokenService.GenerateAdminAccessToken(admin);
        var refreshToken = _tokenService.GenerateRefreshToken();

        _context.RefreshTokens.Add(new Domain.Entities.RefreshToken
        {
            Id = Guid.CreateVersion7(),
            UserId = admin.Id,
            UserType = "admin",
            Token = refreshToken,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        });

        await _context.SaveChangesAsync(cancellationToken);

        return new AdminAuthResponse(
            accessToken,
            refreshToken,
            DateTime.UtcNow.AddDays(7),
            admin.Adapt<AdminUserDto>());
    }
}

public class AdminLoginMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<AdminUser, AdminUserDto>();
    }
}
