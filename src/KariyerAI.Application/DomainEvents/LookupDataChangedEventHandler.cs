using KariyerAI.Domain.Common; 
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.DomainEvents;

public record LookupDataChangedEvent(string CacheKey) : IDomainEvent;

public class LookupDataChangedEventHandler : INotificationHandler<LookupDataChangedEvent>
{
    private readonly ICacheService _cacheService;
    private readonly ILogger<LookupDataChangedEventHandler> _logger;

    public LookupDataChangedEventHandler(ICacheService cacheService, ILogger<LookupDataChangedEventHandler> logger)
    {
        _cacheService = cacheService;
        _logger = logger;
    }

    public async Task Handle(LookupDataChangedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            await _cacheService.RemoveAsync(notification.CacheKey);
            _logger.LogInformation("Cache invalidated for key: {CacheKey}", notification.CacheKey);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to invalidate cache for key: {CacheKey}", notification.CacheKey);
        }
    }
}
