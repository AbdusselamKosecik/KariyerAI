using KariyerAI.Domain.Common; 
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.DomainEvents;

public record JobExpiredEvent(Guid JobId) : IDomainEvent;

public class JobExpiredEventHandler : INotificationHandler<JobExpiredEvent>
{
    private readonly ISearchService _searchService;
    private readonly ILogger<JobExpiredEventHandler> _logger;

    public JobExpiredEventHandler(ISearchService searchService, ILogger<JobExpiredEventHandler> logger)
    {
        _searchService = searchService;
        _logger = logger;
    }

    public async Task Handle(JobExpiredEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            await _searchService.RemoveJobListingAsync(notification.JobId);
            _logger.LogInformation("Job {JobId} removed from Elasticsearch (expired)", notification.JobId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to remove expired job {JobId} from Elasticsearch", notification.JobId);
        }
    }
}
