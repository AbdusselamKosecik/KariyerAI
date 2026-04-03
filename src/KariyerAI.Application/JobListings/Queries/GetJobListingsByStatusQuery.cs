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

public class GetJobListingsByStatusQuery : BaseQueryCommand<PagedResult<JobListingSummaryDto>>
{
    public JobListingStatus? Status { get; set; }
}

public class GetJobListingsByStatusQueryHandler : IRequestHandler<GetJobListingsByStatusQuery, PagedResult<JobListingSummaryDto>>
{
    private readonly IApplicationDbContext _context;

    public GetJobListingsByStatusQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<JobListingSummaryDto>> Handle(GetJobListingsByStatusQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Jobs.AsQueryable();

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

public class GetJobListingsByStatusMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<Job, JobListingSummaryDto>();
    }
}
