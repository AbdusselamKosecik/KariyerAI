using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.DomainEvents;

public record CompanyInsertEvent(Guid CompanyId) : IDomainEvent;

public class CompanyInsertHandler : INotificationHandler<CompanyInsertEvent>
{

    private readonly IApplicationDbContext _context;

    private readonly ISearchService _searchService;
    private readonly ILogger<CompanyInsertHandler> _logger;

    public CompanyInsertHandler(IApplicationDbContext context, ISearchService searchService, ILogger<CompanyInsertHandler> logger)
    {
        _context = context;
        _searchService = searchService;
        _logger = logger;
    }

    public async Task Handle(CompanyInsertEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            var aiTransaction = new AiCreditTransaction
            {
                Id = Guid.CreateVersion7(),
                CompanyId = notification.CompanyId,
                Amount = 50,
                TransactionType = CreditTransactionType.Added,
                Description = $"First Register and Gift Added 50 AI credits.",
                CreatedAt = DateTime.UtcNow
            };

            _context.AiCreditTransactions.Add(aiTransaction);

            var listingtransaction = new ListingCreditTransaction
            {
                Id = Guid.CreateVersion7(),
                CompanyId = notification.CompanyId,
                Amount = 2,
                TransactionType = CreditTransactionType.Added,
                Description = $"First Register and Gift Added 2 listing credits.",
                CreatedAt = DateTime.UtcNow
            };

            _context.ListingCreditTransactions.Add(listingtransaction);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Company {CompanyId} received initial AI and listing credits", notification.CompanyId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to add initial AI and listing credits to Company {CompanyId}", notification.CompanyId);
        }
    }
}
