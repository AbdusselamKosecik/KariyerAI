using Gridify;
using Gridify.EntityFramework;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Application.Common.Models;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.JobListings.Queries;

public class GetJobListingsByCompanyQuery : BaseQueryCommand<PagedResult<JobListingSummaryDto>>
{
    public Guid CompanyId { get; set; }
    public JobListingStatus? Status { get; set; }
}

public class GetJobListingsByCompanyQueryHandler : IRequestHandler<GetJobListingsByCompanyQuery, PagedResult<JobListingSummaryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetJobListingsByCompanyQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<JobListingSummaryDto>> Handle(GetJobListingsByCompanyQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Jobs
            .Where(j => j.CompanyId == request.CompanyId);

        if (request.Status.HasValue)
            query = query.Where(j => j.Status == request.Status.Value);

        var result = await query
            .AsNoTracking()
            .GridifyAsync(request);

        return new PagedResult<JobListingSummaryDto>(
            result.Data.Select(l => l.Adapt<JobListingSummaryDto>()).ToList(),
            result.Count,
            request.Page,
            request.PageSize);
    }
}

public class GetJobListingsByCompanyMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Job, JobListingSummaryDto>();
    }
}
