using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities; 
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.DomainEvents;

public record JobUpdatedEvent(Job Job) : IDomainEvent;

public class JobUpdatedEventHandler : INotificationHandler<JobUpdatedEvent>
{
    private readonly ISearchService _searchService;
    private readonly ILogger<JobUpdatedEventHandler> _logger;

    public JobUpdatedEventHandler(ISearchService searchService, ILogger<JobUpdatedEventHandler> logger)
    {
        _searchService = searchService;
        _logger = logger;
    }

    public async Task Handle(JobUpdatedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            // Re-index the updated job
            await _searchService.IndexJobListingAsync(notification.Job);
            _logger.LogInformation("Job {JobId} re-indexed in Elasticsearch after update", notification.Job.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to re-index job {JobId} in Elasticsearch", notification.Job.Id);
        }
    }
}
