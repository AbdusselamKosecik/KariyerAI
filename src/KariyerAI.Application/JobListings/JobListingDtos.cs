using KariyerAI.Domain.Enums;

namespace KariyerAI.Application.JobListings;

public record JobListingDto(
    Guid Id,
    Guid CompanyId,
    string? CompanyName,
    string? CompanyLogoUrl,
    string PositionTitle,
    string Description,
    JobListingStatus Status,
    byte QualityScore,
    string? Benefits,
    WorkTypeEnum? WorkType,
    decimal? Salary,
    DateTime? PublishedAt,
    DateTime? ExpiresAt,
    int ViewCount,
    string? ImageUrl,
    string? ProvinceName,
    string? DistrictName,
    string? PositionName,
    DateTime CreatedAt);

public record JobListingSummaryDto(
    Guid Id,
    string PositionTitle,
    JobListingStatus Status,
    byte QualityScore,
    int ViewCount,
    DateTime? PublishedAt,
    DateTime? ExpiresAt);
