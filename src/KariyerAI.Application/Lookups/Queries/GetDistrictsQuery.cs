using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Lookups.Queries;

public record GetDistrictsQuery(int ProvinceId) : IRequest<List<DistrictLookupDto>>;

public class GetDistrictsQueryHandler : IRequestHandler<GetDistrictsQuery, List<DistrictLookupDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    public GetDistrictsQueryHandler(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<List<DistrictLookupDto>> Handle(GetDistrictsQuery request, CancellationToken cancellationToken)
    {
        var cacheKey = $"lookup_districts_{request.ProvinceId}";

        var cached = await _cacheService.GetAsync<List<DistrictLookupDto>>(cacheKey);
        if (cached is not null)
        {
            return cached;
        }

        var districts = await _context.Districts
            .Where(d => d.ProvinceId == request.ProvinceId)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var dtos = districts.Select(d => new DistrictLookupDto(d.Id, d.Name, d.ProvinceId)).ToList();

        await _cacheService.SetAsync(cacheKey, dtos, TimeSpan.FromHours(24));

        return dtos;
    }
}
