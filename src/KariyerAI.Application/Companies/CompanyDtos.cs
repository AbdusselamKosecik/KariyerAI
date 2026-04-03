namespace KariyerAI.Application.Companies;

public record CompanyDto(Guid Id, string PhoneNumber, string CompanyName, string Address, int PublishingRightsCount, int AiCredits, string? LogoUrl, DateTime CreatedAt);
public record DashboardDto(string CompanyName, int PublishingRightsCount, int AiCredits, int DraftCount, int ActiveCount, int PassiveCount, int ExpiredCount);
