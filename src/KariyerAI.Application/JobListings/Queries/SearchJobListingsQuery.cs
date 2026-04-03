using KariyerAI.Application.Common.Models;
using KariyerAI.Domain.Interfaces;
using MediatR;

namespace KariyerAI.Application.JobListings.Queries;

public record SearchJobListingsQuery(
    string? Keyword,
    int? MinDaysRemaining,
    int? MaxDaysRemaining,
    string? Province,
    string? WorkType,
    int Page = 1,
    int PageSize = 10) : IRequest<PaginatedList<JobListingDto>>;

public class SearchJobListingsQueryHandler : IRequestHandler<SearchJobListingsQuery, PaginatedList<JobListingDto>>
{
    private readonly ISearchService _searchService;

    public SearchJobListingsQueryHandler(ISearchService searchService)
    {
        _searchService = searchService;
    }

    public async Task<PaginatedList<JobListingDto>> Handle(SearchJobListingsQuery request, CancellationToken cancellationToken)
    {
        DateTime? startDate = request.MinDaysRemaining.HasValue
            ? DateTime.UtcNow.AddDays(request.MinDaysRemaining.Value)
            : null;

        DateTime? endDate = request.MaxDaysRemaining.HasValue
            ? DateTime.UtcNow.AddDays(request.MaxDaysRemaining.Value)
            : null;

        var (items, totalCount) = await _searchService.SearchAsync(
            request.Keyword,
            startDate,
            endDate,
            request.Page,
            request.PageSize);

        var dtos = items.Select(l => new JobListingDto(
            l.Id,
            l.CompanyId,
            l.Company?.CompanyName,
            l.Company?.LogoUrl,
            l.PositionTitle,
            l.Description,
            l.Status,
            l.QualityScore,
            l.Benefits,
            l.WorkType,
            l.Salary,
            l.PublishedAt,
            l.ExpiresAt,
            l.ViewCount,
            l.ImageUrl,
            l.Province?.Name,
            l.District?.Name,
            l.Position?.Name,
            l.CreatedAt)).ToList();

        return PaginatedList<JobListingDto>.Create(dtos, totalCount, request.Page, request.PageSize);
    }
}
