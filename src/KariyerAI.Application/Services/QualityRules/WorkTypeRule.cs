using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;

namespace KariyerAI.Application.Services.QualityRules;

public class WorkTypeRule : IQualityRule
{
    public string Name => "WorkType";
    public byte Score => 1;

    public Task<bool> IsSatisfiedAsync(Job job, ICacheService cacheService)
    {
        return Task.FromResult(job.WorkType.HasValue);
    }
}
