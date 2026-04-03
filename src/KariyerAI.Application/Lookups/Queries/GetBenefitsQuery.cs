using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Lookups.Queries;

public record GetBenefitsQuery : IRequest<List<LookupDto>>;

public class GetBenefitsQueryHandler : IRequestHandler<GetBenefitsQuery, List<LookupDto>>
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;

    private const string CacheKey = "lookup_benefits";

    public GetBenefitsQueryHandler(IApplicationDbContext context, ICacheService cacheService)
    {
        _context = context;
        _cacheService = cacheService;
    }

    public async Task<List<LookupDto>> Handle(GetBenefitsQuery request, CancellationToken cancellationToken)
    {
        var cached = await _cacheService.GetAsync<List<LookupDto>>(CacheKey);
        if (cached is not null)
        {
            return cached;
        }

        var benefits = await _context.Benefits
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var dtos = benefits.Select(b => new LookupDto(b.Id, b.Name)).ToList();

        await _cacheService.SetAsync(CacheKey, dtos, TimeSpan.FromHours(24));

        return dtos;
    }
}
