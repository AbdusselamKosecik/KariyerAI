using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Enums;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.JobListings.Queries;

public record GetLatestJobsQuery(int Count = 6) : IRequest<List<JobListingDto>>;

public class GetLatestJobsQueryHandler : IRequestHandler<GetLatestJobsQuery, List<JobListingDto>>
{
    private readonly IApplicationDbContext _context;

    public GetLatestJobsQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<JobListingDto>> Handle(GetLatestJobsQuery request, CancellationToken cancellationToken)
    {
        var jobs = await _context.Jobs
            .Include(j => j.Company)
            .Include(j => j.Province)
            .Where(j => j.Status == JobListingStatus.Active)
            .OrderByDescending(j => j.PublishedAt)
            .Take(request.Count)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return jobs.Select(j => j.Adapt<JobListingDto>()).ToList();
    }
}
