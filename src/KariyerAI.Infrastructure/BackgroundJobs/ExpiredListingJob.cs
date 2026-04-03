using KariyerAI.Domain.Enums;
using KariyerAI.Domain.Interfaces;
using KariyerAI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Infrastructure.BackgroundJobs;

public class ExpiredListingJob : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<ExpiredListingJob> _logger;
    private static readonly TimeSpan Interval = TimeSpan.FromHours(1);

    public ExpiredListingJob(
        IServiceScopeFactory scopeFactory,
        ILogger<ExpiredListingJob> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessExpiredListingsAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while processing expired listings.");
            }

            await Task.Delay(Interval, stoppingToken);
        }
    }

    private async Task ProcessExpiredListingsAsync(CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var searchService = scope.ServiceProvider.GetRequiredService<ISearchService>();

        var expiredListings = await context.Jobs
            .Where(j => j.Status == JobListingStatus.Active && j.ExpiresAt <= DateTime.UtcNow)
            .ToListAsync(cancellationToken);

        foreach (var listing in expiredListings)
        {
            listing.Status = JobListingStatus.Expired;

            try
            {
                await searchService.RemoveJobListingAsync(listing.Id);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to remove expired listing {ListingId} from search index.", listing.Id);
            }
        }

        if (expiredListings.Count > 0)
        {
            await context.SaveChangesAsync(cancellationToken);
            _logger.LogInformation("Marked {Count} listings as expired.", expiredListings.Count);
        }
    }
}
