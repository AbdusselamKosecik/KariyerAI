using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.QueryDsl;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace KariyerAI.Infrastructure.Search;

public class ElasticsearchService : ISearchService
{
    private readonly ElasticsearchClient _client;
    private readonly ILogger<ElasticsearchService> _logger;
    private const string IndexName = "job_listings";

    public ElasticsearchService(ElasticsearchClient client, ILogger<ElasticsearchService> logger)
    {
        _client = client;
        _logger = logger;
    }

    private bool _indexChecked;

    private async Task EnsureIndexAsync()
    {
        if (_indexChecked) return;
        var exists = await _client.Indices.ExistsAsync(IndexName);
        if (!exists.Exists)
        {
            await _client.Indices.CreateAsync<JobListingDocument>(IndexName, c => c
                .Mappings(m => m
                    .Dynamic(Elastic.Clients.Elasticsearch.Mapping.DynamicMapping.False)
                    .Properties(p => p
                        .Keyword(k => k.Id)
                        .Keyword(k => k.CompanyId)
                        .Text(k => k.CompanyName)
                        .Text(k => k.PositionTitle)
                        .Text(k => k.Description)
                        .Text(k => k.Benefits)
                        .Keyword(k => k.WorkType)
                        .FloatNumber(k => k.Salary)
                        .IntegerNumber(k => k.QualityScore)
                        .Date(k => k.PublishedAt)
                        .Date(k => k.ExpiresAt)
                        .Text(k => k.ProvinceName)
                        .Text(k => k.DistrictName)
                        .IntegerNumber(k => k.ViewCount)
                    )));
            _logger.LogInformation("Created ES index '{Index}' with mappings", IndexName);
        }
        _indexChecked = true;
    }

    public async Task IndexJobListingAsync(Job job)
    {
        try
        {
            await EnsureIndexAsync();
            var document = new JobListingDocument
            {
                Id = job.Id,
                CompanyId = job.CompanyId,
                CompanyName = job.Company?.CompanyName ?? string.Empty,
                PositionTitle = job.PositionTitle,
                Description = job.Description,
                Benefits = job.Benefits,
                WorkType = job.WorkType.HasValue ? (int)job.WorkType.Value : null,
                Status = (int)job.Status,
                Salary = job.Salary,
                QualityScore = job.QualityScore,
                PublishedAt = job.PublishedAt,
                ExpiresAt = job.ExpiresAt,
                ProvinceName = job.Province?.Name,
                DistrictName = job.District?.Name,
                ImageUrl = job.ImageUrl,
                ViewCount = job.ViewCount
            };

            var response = await _client.IndexAsync(document, idx => idx
                .Index(IndexName)
                .Id(document.Id.ToString()));

            if (!response.IsValidResponse)
                _logger.LogWarning("ES index failed for job {JobId}: {Error}", job.Id, response.DebugInformation);
            else
                _logger.LogInformation("ES indexed job {JobId}", job.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ES index error for job {JobId}", job.Id);
        }
    }

    public async Task RemoveJobListingAsync(Guid jobListingId)
    {
        try
        {
            await _client.DeleteAsync(IndexName, jobListingId.ToString());
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "ES delete error for job {JobId}", jobListingId);
        }
    }

    public async Task<(IEnumerable<Job> Items, int TotalCount)> SearchAsync(
        string? keyword = null,
        DateTime? startDate = null,
        DateTime? endDate = null,
        int page = 1,
        int pageSize = 10)
    {
        try
        {
            // Check if index exists
            var existsResponse = await _client.Indices.ExistsAsync(IndexName);
            if (!existsResponse.Exists)
            {
                _logger.LogWarning("ES index '{Index}' does not exist yet", IndexName);
                return ([], 0);
            }

            var queries = new List<Query>();

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                queries.Add(new QueryStringQuery
                {
                    Query = $"*{keyword}*",
                    Fields = new[] { "positionTitle", "description", "companyName" },
                    DefaultOperator = Operator.Or,
                    AnalyzeWildcard = true
                });
            }

            if (startDate.HasValue || endDate.HasValue)
            {
                var dateRange = new DateRangeQuery(new Elastic.Clients.Elasticsearch.Field("expiresAt"));
                if (startDate.HasValue) dateRange.Gte = startDate.Value;
                if (endDate.HasValue) dateRange.Lte = endDate.Value;
                queries.Add(dateRange);
            }

            Query finalQuery = queries.Count == 0
                ? new MatchAllQuery()
                : new BoolQuery { Must = queries };

            var response = await _client.SearchAsync<JobListingDocument>(s => s
                .Index(IndexName)
                .From((page - 1) * pageSize)
                .Size(pageSize)
                .Sort(so => so.Field("publishedAt", d => d.Order(SortOrder.Desc)))
                .Query(finalQuery));

            if (!response.IsValidResponse)
            {
                _logger.LogWarning("ES search failed: {Error}", response.DebugInformation);
                return ([], 0);
            }

            var totalCount = (int)response.Total;

            var items = response.Documents.Select(doc => new Job
            {
                Id = doc.Id,
                CompanyId = doc.CompanyId,
                PositionTitle = doc.PositionTitle,
                Description = doc.Description,
                Benefits = doc.Benefits,
                WorkType = doc.WorkType.HasValue ? (Domain.Enums.WorkTypeEnum)doc.WorkType.Value : null,
                Status = (Domain.Enums.JobListingStatus)doc.Status,
                Salary = doc.Salary,
                QualityScore = (byte)doc.QualityScore,
                PublishedAt = doc.PublishedAt,
                ExpiresAt = doc.ExpiresAt,
                ImageUrl = doc.ImageUrl,
                ViewCount = doc.ViewCount,
                Company = new Company { CompanyName = doc.CompanyName }
            }).ToList();

            return (items, totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "ES search error");
            return ([], 0);
        }
    }
}
