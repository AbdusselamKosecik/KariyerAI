using KariyerAI.Application.Services.QualityRules;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;

namespace KariyerAI.Application.Services;

public class QualityScoreCalculator
{
    private readonly IEnumerable<IQualityRule> _rules;

    public QualityScoreCalculator(IEnumerable<IQualityRule> rules)
    {
        _rules = rules;
    }

    public async Task<byte> CalculateAsync(Job job, ICacheService cacheService)
    {
        byte score = 0;

        foreach (var rule in _rules)
        {
            if (await rule.IsSatisfiedAsync(job, cacheService))
            {
                score += rule.Score;
            }
        }

        return score;
    }
}
