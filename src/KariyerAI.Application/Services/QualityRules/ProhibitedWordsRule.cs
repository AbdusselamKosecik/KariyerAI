using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;

namespace KariyerAI.Application.Services.QualityRules;

public class ProhibitedWordsRule : IQualityRule
{
    public string Name => "ProhibitedWords";
    public byte Score => 2;

    public async Task<bool> IsSatisfiedAsync(Job job, ICacheService cacheService)
    {
        var prohibitedWords = await cacheService.GetProhibitedWordsAsync();

        bool hasNoProhibitedWords = true;

        if (prohibitedWords.Any())
        {
            var text = $"{job.PositionTitle} {job.Description}".ToLowerInvariant();
            hasNoProhibitedWords = !prohibitedWords.Any(w => text.Contains(w.ToLowerInvariant()));
        }

        job.HasProhibitedWord = !hasNoProhibitedWords;

        return hasNoProhibitedWords;
    }
}
