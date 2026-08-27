using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;

namespace KariyerAI.Application.Services.QualityRules;

public class SalaryRule : IQualityRule
{
    public string Name => "Salary";
    public byte Score => 1;

    public Task<bool> IsSatisfiedAsync(Job job, ICacheService cacheService)
    {
        return Task.FromResult(job.Salary.HasValue && job.Salary.Value > 0);
    }
}
