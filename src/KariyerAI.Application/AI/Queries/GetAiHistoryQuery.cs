using Gridify;
using Gridify.EntityFramework;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Application.Common.Models;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities;
using Mapster;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.AI.Queries;

public class GetAiHistoryQuery : BaseQueryCommand<PagedResult<AiCreditDto>>
{
    public Guid CompanyId { get; set; }
}

public class GetAiHistoryQueryHandler : IRequestHandler<GetAiHistoryQuery, PagedResult<AiCreditDto>>
{
    private readonly IApplicationDbContext _context;

    public GetAiHistoryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<AiCreditDto>> Handle(GetAiHistoryQuery request, CancellationToken cancellationToken)
    {
        var result = await _context.AiCreditTransactions
            .Where(t => t.CompanyId == request.CompanyId)
            .AsNoTracking()
            .GridifyAsync(request);

        return new PagedResult<AiCreditDto>(
            result.Data.Select(t => t.Adapt<AiCreditDto>()).ToList(),
            result.Count,
            request.Page,
            request.PageSize);
    }
}

public class GetAiHistoryMappingProfile : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<AiCreditTransaction, AiCreditDto>();
    }
}
