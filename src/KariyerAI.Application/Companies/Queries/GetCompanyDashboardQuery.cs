using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Companies.Queries;

public record GetCompanyDashboardQuery(Guid CompanyId) : IRequest<DashboardDto>;

public class GetCompanyDashboardQueryHandler : IRequestHandler<GetCompanyDashboardQuery, DashboardDto>
{
    private readonly IApplicationDbContext _context;

    public GetCompanyDashboardQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardDto> Handle(GetCompanyDashboardQuery request, CancellationToken cancellationToken)
    {
        var company = await _context.Companies
            .FirstOrDefaultAsync(c => c.Id == request.CompanyId, cancellationToken)
            ?? throw new NotFoundException(nameof(Company), request.CompanyId);

        var listings = await _context.Jobs
            .Where(j => j.CompanyId == request.CompanyId)
            .ToListAsync(cancellationToken);

        return new DashboardDto(
            company.CompanyName,
            company.PublishingRightsCount,
            company.AiCredits,
            listings.Count(l => l.Status == JobListingStatus.Draft),
            listings.Count(l => l.Status == JobListingStatus.Active),
            listings.Count(l => l.Status == JobListingStatus.Passive),
            listings.Count(l => l.Status == JobListingStatus.Expired));
    }
}
