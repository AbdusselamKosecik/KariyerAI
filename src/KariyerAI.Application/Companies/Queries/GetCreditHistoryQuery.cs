using Gridify;
using Gridify.EntityFramework;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Application.Common.Models;
using KariyerAI.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Application.Companies.Queries;

public record CreditHistoryItem(
    Guid Id,
    string Type,       // "ai" or "listing"
    int Amount,
    string TransactionType,
    string? Description,
    DateTime CreatedAt);

public class GetCreditHistoryQuery : BaseQueryCommand<PagedResult<CreditHistoryItem>>
{
    public Guid CompanyId { get; set; }
}

public class GetCreditHistoryQueryHandler : IRequestHandler<GetCreditHistoryQuery, PagedResult<CreditHistoryItem>>
{
    private readonly IApplicationDbContext _context;

    public GetCreditHistoryQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<CreditHistoryItem>> Handle(GetCreditHistoryQuery request, CancellationToken cancellationToken)
    {
        var aiItems = await _context.AiCreditTransactions
            .Where(t => t.CompanyId == request.CompanyId)
            .AsNoTracking()
            .Select(t => new CreditHistoryItem(
                t.Id, "ai", t.Amount, t.TransactionType.ToString(),
                t.Description, t.CreatedAt))
            .ToListAsync(cancellationToken);

        var listingItems = await _context.ListingCreditTransactions
            .Where(t => t.CompanyId == request.CompanyId)
            .AsNoTracking()
            .Select(t => new CreditHistoryItem(
                t.Id, "listing", t.Amount, t.TransactionType.ToString(),
                t.Description, t.CreatedAt))
            .ToListAsync(cancellationToken);

        var combined = aiItems.Concat(listingItems)
            .OrderByDescending(c => c.CreatedAt)
            .AsQueryable()
            .Gridify(request);

        return new PagedResult<CreditHistoryItem>(
            combined.Data.ToList(),
            combined.Count,
            request.Page,
            request.PageSize);
    }
}
