using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities; 
using KariyerAI.Domain.Interfaces;
using MediatR;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.DomainEvents;

public record JobPublishedEvent(Job Job) : IDomainEvent;

public class JobPublishedEventHandler : INotificationHandler<JobPublishedEvent>
{
    private readonly ISearchService _searchService;
    private readonly ILogger<JobPublishedEventHandler> _logger;

    public JobPublishedEventHandler(ISearchService searchService, ILogger<JobPublishedEventHandler> logger)
    {
        _searchService = searchService;
        _logger = logger;
    }

    public async Task Handle(JobPublishedEvent notification, CancellationToken cancellationToken)
    {
        try
        {
            await _searchService.IndexJobListingAsync(notification.Job);
            _logger.LogInformation("Job {JobId} indexed in Elasticsearch", notification.Job.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to index job {JobId} in Elasticsearch", notification.Job.Id);
        }
    }
}
