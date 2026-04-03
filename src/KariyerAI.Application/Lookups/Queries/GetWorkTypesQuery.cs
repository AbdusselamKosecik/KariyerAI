using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Lookups.Queries;

public record GetWorkTypesQuery : IRequest<List<LookupDto>>;

public class GetWorkTypesQueryHandler : IRequestHandler<GetWorkTypesQuery, List<LookupDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    private const string CacheKey = "lookup_worktypes";

    public GetWorkTypesQueryHandler(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<List<LookupDto>> Handle(GetWorkTypesQuery request, CancellationToken cancellationToken)
    {
        var cached = await _cacheService.GetAsync<List<LookupDto>>(CacheKey);
        if (cached is not null)
        {
            return cached;
        }

        var workTypes = await _context.WorkTypes
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var dtos = workTypes.Select(w => new LookupDto(w.Id, w.Name)).ToList();

        await _cacheService.SetAsync(CacheKey, dtos, TimeSpan.FromHours(24));

        return dtos;
    }
}
