using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;
using KariyerAI.Domain.ValueObjects;

namespace KariyerAI.Application.Services;

public class QualityScoreCalculator
{
    public async Task<byte> CalculateAsync(Job job, ICacheService cacheService)
    {
        bool hasWorkType = job.WorkType.HasValue;
        bool hasSalary = job.Salary.HasValue && job.Salary.Value > 0;
        bool hasBenefits = !string.IsNullOrWhiteSpace(job.Benefits);

        // Check prohibited words in real-time
        var prohibitedWords = await cacheService.GetProhibitedWordsAsync();
        bool hasNoProhibitedWords = true;

        if (prohibitedWords.Any())
        {
            var text = $"{job.PositionTitle} {job.Description}".ToLowerInvariant();
            hasNoProhibitedWords = !prohibitedWords.Any(w => text.Contains(w.ToLowerInvariant()));
        }

        // Update the flag on entity
        job.HasProhibitedWord = !hasNoProhibitedWords;

        return QualityScore.Calculate(hasWorkType, hasSalary, hasBenefits, hasNoProhibitedWords);
    }
}
