using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Lookups.Queries;

public record GetPositionsQuery : IRequest<List<LookupDto>>;

public class GetPositionsQueryHandler : IRequestHandler<GetPositionsQuery, List<LookupDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    private const string CacheKey = "lookup_positions";

    public GetPositionsQueryHandler(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<List<LookupDto>> Handle(GetPositionsQuery request, CancellationToken cancellationToken)
    {
        var cached = await _cacheService.GetAsync<List<LookupDto>>(CacheKey);
        if (cached is not null)
        {
            return cached;
        }

        var positions = await _context.Positions
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var dtos = positions.Select(p => new LookupDto(p.Id, p.Name)).ToList();

        await _cacheService.SetAsync(CacheKey, dtos, TimeSpan.FromHours(24));

        return dtos;
    }
}
