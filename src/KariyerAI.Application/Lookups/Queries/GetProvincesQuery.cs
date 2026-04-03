using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Lookups.Queries;

public record GetProvincesQuery : IRequest<List<ProvinceLookupDto>>;

public class GetProvincesQueryHandler : IRequestHandler<GetProvincesQuery, List<ProvinceLookupDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    private const string CacheKey = "lookup_provinces";

    public GetProvincesQueryHandler(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<List<ProvinceLookupDto>> Handle(GetProvincesQuery request, CancellationToken cancellationToken)
    {
        var cached = await _cacheService.GetAsync<List<ProvinceLookupDto>>(CacheKey);
        if (cached is not null)
        {
            return cached;
        }

        var provinces = await _context.Provinces
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var dtos = provinces.Select(p => new ProvinceLookupDto(p.Id, p.Name)).ToList();

        await _cacheService.SetAsync(CacheKey, dtos, TimeSpan.FromHours(24));

        return dtos;
    }
}
