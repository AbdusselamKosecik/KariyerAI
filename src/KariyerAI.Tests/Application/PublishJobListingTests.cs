using FluentAssertions;
using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Application.JobListings.Commands;
using KariyerAI.Application.Services;
using KariyerAI.Application.Services.QualityRules;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using KariyerAI.Domain.Interfaces;
using KariyerAI.Infrastructure.Persistence;
using KariyerAI.Tests.Integration;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace KariyerAI.Tests.Application;

public class PublishJobListingTests : IDisposable
{
    private readonly ApplicationDbContext _dbContext;
    private readonly Mock<ICacheService> _cacheServiceMock = new();
    private readonly PublishJobListingCommandHandler _handler;

    public PublishJobListingTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"PublishJobTest_{Guid.CreateVersion7()}")
            .Options;

        _dbContext = new TestApplicationDbContext(options);

        _cacheServiceMock
            .Setup(x => x.GetProhibitedWordsAsync())
            .ReturnsAsync(Enumerable.Empty<string>());

        var qualityScoreCalculator = new QualityScoreCalculator(new IQualityRule[]
        {
            new WorkTypeRule(),
            new SalaryRule(),
            new BenefitsRule(),
            new ProhibitedWordsRule()
        });

        _handler = new PublishJobListingCommandHandler(
            _dbContext,
            _cacheServiceMock.Object,
            qualityScoreCalculator);
    }

    [Fact]
    public async Task Handle_ValidDraftJob_PublishesSuccessfully()
    {
        // Arrange
        var companyId = Guid.CreateVersion7();
        var jobId = Guid.CreateVersion7();

        var company = new Company
        {
            Id = companyId,
            PhoneNumber = "5421234567",
            CompanyName = "Test Firma",
            Address = "Istanbul",
            PublishingRightsCount = 2,
            AiCredits = 50
        };

        var job = new Job
        {
            Id = jobId,
            CompanyId = companyId,
            PositionTitle = "Yazilim Gelistirici",
            Description = "Test aciklamasi detayli",
            Status = JobListingStatus.Draft,
            WorkType = WorkTypeEnum.FullTime,
            Salary = 30000m,
            Benefits = "Yemek karti"
        };

        _dbContext.Companies.Add(company);
        _dbContext.Jobs.Add(job);
        await _dbContext.SaveChangesAsync();

        // Act
        var result = await _handler.Handle(new PublishJobListingCommand(jobId), CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be(JobListingStatus.Active);
        company.PublishingRightsCount.Should().Be(1);
    }

    [Fact]
    public async Task Handle_InsufficientCredits_ThrowsBusinessRuleException()
    {
        // Arrange
        var companyId = Guid.CreateVersion7();
        var jobId = Guid.CreateVersion7();

        var company = new Company
        {
            Id = companyId,
            PhoneNumber = "5421234567",
            CompanyName = "Test Firma",
            Address = "Istanbul",
            PublishingRightsCount = 0,
            AiCredits = 50
        };

        var job = new Job
        {
            Id = jobId,
            CompanyId = companyId,
            PositionTitle = "Test Pozisyon",
            Description = "Test aciklamasi detayli",
            Status = JobListingStatus.Draft
        };

        _dbContext.Companies.Add(company);
        _dbContext.Jobs.Add(job);
        await _dbContext.SaveChangesAsync();

        // Act & Assert
        var act = () => _handler.Handle(new PublishJobListingCommand(jobId), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*publishing_rights*");
    }

    [Fact]
    public async Task Handle_AlreadyActiveJob_ThrowsBusinessRuleException()
    {
        // Arrange
        var companyId = Guid.CreateVersion7();
        var jobId = Guid.CreateVersion7();

        var company = new Company
        {
            Id = companyId,
            PhoneNumber = "5421234567",
            CompanyName = "Test Firma",
            Address = "Istanbul",
            PublishingRightsCount = 2,
            AiCredits = 50
        };

        var job = new Job
        {
            Id = jobId,
            CompanyId = companyId,
            PositionTitle = "Test Pozisyon",
            Description = "Test aciklamasi detayli",
            Status = JobListingStatus.Active
        };

        _dbContext.Companies.Add(company);
        _dbContext.Jobs.Add(job);
        await _dbContext.SaveChangesAsync();

        // Act & Assert
        var act = () => _handler.Handle(new PublishJobListingCommand(jobId), CancellationToken.None);

        await act.Should().ThrowAsync<BusinessRuleException>()
            .WithMessage("*listing_publish_invalid_status*");
    }

    public void Dispose()
    {
        _dbContext.Database.EnsureDeleted();
        _dbContext.Dispose();
    }
}
