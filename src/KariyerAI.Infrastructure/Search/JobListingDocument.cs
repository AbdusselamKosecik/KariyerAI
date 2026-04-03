namespace KariyerAI.Infrastructure.Search;

public class JobListingDocument
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string CompanyName { get; set; } = default!;
    public string PositionTitle { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string? Benefits { get; set; }
    public int? WorkType { get; set; }
    public int Status { get; set; }
    public decimal? Salary { get; set; }
    public int QualityScore { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public string? ProvinceName { get; set; }
    public string? DistrictName { get; set; }
    public string? ImageUrl { get; set; }
    public int ViewCount { get; set; }
}
