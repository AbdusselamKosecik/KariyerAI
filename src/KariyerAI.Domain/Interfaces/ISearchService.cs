using KariyerAI.Domain.Entities;

namespace KariyerAI.Domain.Interfaces;

public interface ISearchService
{
    Task IndexJobListingAsync(Job job);
    Task RemoveJobListingAsync(Guid jobListingId);
    Task<(IEnumerable<Job> Items, int TotalCount)> SearchAsync(
        string? keyword = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10);
}
