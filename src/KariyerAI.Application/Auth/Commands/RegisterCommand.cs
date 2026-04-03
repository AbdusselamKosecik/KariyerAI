using FluentValidation;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Application.Companies;
using KariyerAI.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Auth.Commands;

public record RegisterCommand(
    string PhoneNumber,
    string CompanyName,
    string Address,
    string Password) : IRequest<AuthResponse>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("validation.phone_required")
            .MinimumLength(10).WithMessage("validation.phone_min_length");

        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("validation.company_name_required")
            .MinimumLength(2).WithMessage("validation.company_name_min_length")
            .MaximumLength(200).WithMessage("validation.company_name_max_length");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("validation.address_required");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("validation.password_required")
            .MinimumLength(6).WithMessage("validation.password_min_length");
    }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthResponse>
{
    private readonly IApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;

    public RegisterCommandHandler(
        IApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    public async Task<AuthResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.Companies
            .AnyAsync(c => c.PhoneNumber == request.PhoneNumber, cancellationToken);

        if (exists)
            throw new InvalidOperationException("errors.phone_already_registered");

        var hash = _passwordHasher.HashPassword(request.Password);

        var company = new Company
        {
            Id = Guid.CreateVersion7(),
            PhoneNumber = request.PhoneNumber,
            CompanyName = request.CompanyName,
            Address = request.Address,
            PasswordHash = hash,
            PublishingRightsCount = 2,
            AiCredits = 50
        };

        _context.Companies.Add(company);

        var accessToken = _tokenService.GenerateAccessToken(company);
        var refreshTokenValue = _tokenService.GenerateRefreshToken();

        var refreshToken = new Domain.Entities.RefreshToken
        {
            Id = Guid.CreateVersion7(),
            UserId = company.Id,
            UserType = "company",
            Token = refreshTokenValue,
            CreatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddDays(7)
        };

        _context.RefreshTokens.Add(refreshToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new AuthResponse(
            accessToken,
            refreshTokenValue,
            refreshToken.ExpiresAt,
            company.Adapt<CompanyDto>());
    }
}

public class RegisterMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Company, CompanyDto>();
    }
}
