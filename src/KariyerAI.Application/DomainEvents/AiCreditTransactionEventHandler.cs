using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.DomainEvents;

public record AiCreditTransactionEvent(AiCreditTransaction Entity) : IDomainEvent;

public class AiCreditTransactionEventHandler : INotificationHandler<AiCreditTransactionEvent>
{
    private readonly IApplicationDbContext _context;
    private readonly ISearchService _searchService;
    private readonly ILogger<AiCreditTransactionEventHandler> _logger;

    public AiCreditTransactionEventHandler(IApplicationDbContext context, ISearchService searchService, ILogger<AiCreditTransactionEventHandler> logger)
    {
        _context = context;
        _searchService = searchService;
        _logger = logger;
    }

    public async Task Handle(AiCreditTransactionEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var amount = _context.AiCreditTransactions.Where(x => x.CompanyId == notification.Entity.CompanyId).Sum(x => x.Amount);
            _context.Companies.Where(x => x.Id == notification.Entity.CompanyId).ExecuteUpdate(s => s.SetProperty(p => p.AiCredits, amount));

            _logger.LogInformation("Add Amount {Amount} to Company {CompanyId}", amount, notification.Entity.CompanyId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add AI credits to Company {CompanyId}", notification.Entity.CompanyId);
        }
    }
}
