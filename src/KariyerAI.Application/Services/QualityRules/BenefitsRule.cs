using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;

namespace KariyerAI.Application.Services.QualityRules;

public class BenefitsRule : IQualityRule
{
    public string Name => "Benefits";
    public byte Score => 1;

    public Task<bool> IsSatisfiedAsync(Job job, ICacheService cacheService)
    {
        return Task.FromResult(!string.IsNullOrWhiteSpace(job.Benefits));
    }
}
