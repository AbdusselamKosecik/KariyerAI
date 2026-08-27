using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;

namespace KariyerAI.Application.Services.QualityRules;

public interface IQualityRule
{
    string Name { get; }
    byte Score { get; }
    Task<bool> IsSatisfiedAsync(Job job, ICacheService cacheService);
}
