using KariyerAI.Domain.Common;
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.DomainEvents;

public record JobDeactivatedEvent(Guid JobId) : IDomainEvent;

public class JobDeactivatedEventHandler : INotificationHandler<JobDeactivatedEvent>
{
    private readonly ISearchService _searchService;
    private readonly ILogger<JobDeactivatedEventHandler> _logger;

    public JobDeactivatedEventHandler(ISearchService searchService, ILogger<JobDeactivatedEventHandler> logger)
    {
        _searchService = searchService;
        _logger = logger;
    }

    public async Task Handle(JobDeactivatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            await _searchService.RemoveJobListingAsync(notification.JobId);
            _logger.LogInformation("Job {JobId} removed from Elasticsearch (deactivated)", notification.JobId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to remove job {JobId} from Elasticsearch", notification.JobId);
        }
    }
}
