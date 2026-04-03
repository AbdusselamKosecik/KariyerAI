using FluentValidation;
using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Companies.Commands;

public record CreateCompanyCommand(
    string PhoneNumber,
    string CompanyName,
    string Address) : IRequest<CompanyDto>;

public class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("validation.phone_required");

        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("validation.company_name_required")
            .MinimumLength(2).WithMessage("validation.company_name_min_length")
            .MaximumLength(200).WithMessage("validation.company_name_max_length");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("validation.address_required");
    }
}

public class CreateCompanyCommandHandler : IRequestHandler<CreateCompanyCommand, CompanyDto>
{
    private readonly IApplicationDbContext _context;

    public CreateCompanyCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CompanyDto> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var existing = await _context.Companies
            .FirstOrDefaultAsync(c => c.PhoneNumber == request.PhoneNumber, cancellationToken);
        if (existing is not null)
        {
            throw new BusinessRuleException("errors.phone_already_registered");
        }

        var company = new Company
        {
            Id = Guid.CreateVersion7(),
            PhoneNumber = request.PhoneNumber,
            CompanyName = request.CompanyName,
            Address = request.Address,
            PublishingRightsCount = 2,
            AiCredits = 50,
            CreatedAt = DateTime.UtcNow
        };

        _context.Companies.Add(company);
        await _context.SaveChangesAsync(cancellationToken);

        return company.Adapt<CompanyDto>();
    }
}

public class CreateCompanyMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Company, CompanyDto>();
    }
}
