using KariyerAI.Application.Services;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.DomainEvents;

public record ProhibitedWordChangedEvent : IDomainEvent;

public class ProhibitedWordChangedEventHandler : INotificationHandler<ProhibitedWordChangedEvent>
{
    private readonly ICacheService _cacheService;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ProhibitedWordChangedEventHandler> _logger;

    public ProhibitedWordChangedEventHandler(
        ICacheService cacheService,
        IServiceProvider serviceProvider,
        ILogger<ProhibitedWordChangedEventHandler> logger)
    {
        _cacheService = cacheService;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public async Task Handle(ProhibitedWordChangedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            // 1. Invalidate cache
            await _cacheService.RemoveAsync(CacheKeys.ProhibitedWords);
            _logger.LogInformation("Prohibited words cache invalidated");

            // 2. Scan all jobs and update HasProhibitedWord flag
            using var scope = _serviceProvider.CreateScope();
            var scanService = scope.ServiceProvider.GetRequiredService<ProhibitedWordScanService>();
            await scanService.ScanAllJobsAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to process prohibited word change");
        }
    }
}
