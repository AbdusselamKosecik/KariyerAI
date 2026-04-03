using FluentValidation;
using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Companies.Commands;

public record UpdateCompanyCommand(
    Guid Id,
    string CompanyName,
    string Address) : IRequest<CompanyDto>;

public class UpdateCompanyCommandValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("validation.company_id_required");

        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("validation.company_name_required");
    }
}

public class UpdateCompanyCommandHandler : IRequestHandler<UpdateCompanyCommand, CompanyDto>
{
    private readonly IApplicationDbContext _context;

    public UpdateCompanyCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CompanyDto> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Company), request.Id);

        company.CompanyName = request.CompanyName;
        company.Address = request.Address;
        company.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return company.Adapt<CompanyDto>();
    }
}

public class UpdateCompanyMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Company, CompanyDto>();
    }
}
