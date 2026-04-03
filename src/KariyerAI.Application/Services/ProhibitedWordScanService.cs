using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Application.Services;

public class ProhibitedWordScanService
{
    private readonly IApplicationDbContext _context;
    private readonly ICacheService _cacheService;
    private readonly ILogger<ProhibitedWordScanService> _logger;

    public ProhibitedWordScanService(
        IApplicationDbContext context,
        ICacheService cacheService,
        ILogger<ProhibitedWordScanService> logger)
    {
        _context = context;
        _cacheService = cacheService;
        _logger = logger;
    }

    /// <summary>
    /// Scan all jobs and update HasProhibitedWord flag based on current prohibited words list.
    /// Call this when prohibited words are added/removed.
    /// </summary>
    public async Task ScanAllJobsAsync(CancellationToken cancellationToken = default)
    {
        var prohibitedWords = (await _cacheService.GetProhibitedWordsAsync())
            .Select(w => w.ToLowerInvariant())
            .ToList();

        if (prohibitedWords.Count == 0)
        {
            // No prohibited words — clear all flags
            await _context.Jobs
                .Where(j => j.HasProhibitedWord)
                .ExecuteUpdateAsync(s => s.SetProperty(j => j.HasProhibitedWord, false), cancellationToken);

            _logger.LogInformation("Cleared HasProhibitedWord for all jobs (no prohibited words)");
            return;
        }

        // Get all jobs
        var jobs = await _context.Jobs
            .Select(j => new { j.Id, j.PositionTitle, j.Description, j.HasProhibitedWord })
            .ToListAsync(cancellationToken);

        var updates = new List<(Guid Id, bool HasProhibited)>();

        foreach (var job in jobs)
        {
            var text = $"{job.PositionTitle} {job.Description}".ToLowerInvariant();
            var hasProhibited = prohibitedWords.Any(w => text.Contains(w));

            if (hasProhibited != job.HasProhibitedWord)
            {
                updates.Add((job.Id, hasProhibited));
            }
        }

        if (updates.Count > 0)
        {
            // Batch update — set true
            var trueIds = updates.Where(u => u.HasProhibited).Select(u => u.Id).ToList();
            if (trueIds.Count > 0)
            {
                await _context.Jobs
                    .Where(j => trueIds.Contains(j.Id))
                    .ExecuteUpdateAsync(s => s.SetProperty(j => j.HasProhibitedWord, true), cancellationToken);
            }

            // Batch update — set false
            var falseIds = updates.Where(u => !u.HasProhibited).Select(u => u.Id).ToList();
            if (falseIds.Count > 0)
            {
                await _context.Jobs
                    .Where(j => falseIds.Contains(j.Id))
                    .ExecuteUpdateAsync(s => s.SetProperty(j => j.HasProhibitedWord, false), cancellationToken);
            }

            _logger.LogInformation("Scanned {Total} jobs, updated {Count} HasProhibitedWord flags", jobs.Count, updates.Count);
        }
    }
}
