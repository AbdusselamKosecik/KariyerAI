using FluentAssertions;
using KariyerAI.Application.Auth.Commands;
using KariyerAI.Application.Common.Exceptions;
using KariyerAI.Application.JobListings.Commands;
using KariyerAI.Domain.Enums;

namespace KariyerAI.Tests.Integration;

public class JobListingIntegrationTests : IDisposable
{
    private readonly TestFixture _fixture;

    public JobListingIntegrationTests()
    {
        _fixture = new TestFixture();
    }

    private async Task<Guid> RegisterCompanyAsync()
    {
        var phone = $"555{Random.Shared.Next(1000000, 9999999)}";
        var result = await _fixture.SendAsync(
            new RegisterCommand(phone, "Test Firma", "Test Adres", "sifre123"));
        return result.Company.Id;
    }

    [Fact]
    public async Task CreateJobListing_ShouldCreateAsDraft()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        // Act
        var result = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "Yazilim Gelistirici", "Deneyimli bir yazilim gelistirici ariyoruz",
            "Yemek, Saglik Sigortasi", WorkTypeEnum.FullTime, 25000m, null, null, null));

        // Assert
        result.Should().NotBeNull();
        result.Status.Should().Be(JobListingStatus.Draft);
        result.PositionTitle.Should().Be("Yazilim Gelistirici");
        result.CompanyId.Should().Be(companyId);
        result.QualityScore.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task PublishJobListing_ShouldSetActiveAndDecrementCredits()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        var createResult = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "Backend Developer", "Deneyimli backend developer araniyor pozisyonu",
            "Yemek karti", WorkTypeEnum.FullTime, 30000m, null, null, null));

        // Act
        var publishResult = await _fixture.SendAsync(new PublishJobListingCommand(createResult.Id));

        // Assert
        publishResult.Status.Should().Be(JobListingStatus.Active);
        publishResult.PublishedAt.Should().NotBeNull();
        publishResult.ExpiresAt.Should().NotBeNull();
        publishResult.ExpiresAt!.Value.Should().BeCloseTo(DateTime.UtcNow.AddDays(15), TimeSpan.FromMinutes(1));
        publishResult.QualityScore.Should().BeGreaterThan(0);

        // Verify credits decremented
        var company = await _fixture.DbContext.Companies.FindAsync(companyId);
        company!.PublishingRightsCount.Should().Be(1);
    }

    [Fact]
    public async Task DeactivateJobListing_ShouldSetPassive()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        var createResult = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "Frontend Developer", "React deneyimli frontend developer araniyor",
            null, WorkTypeEnum.FullTime, 20000m, null, null, null));

        await _fixture.SendAsync(new PublishJobListingCommand(createResult.Id));

        // Act
        await _fixture.SendAsync(new DeactivateJobListingCommand(createResult.Id));

        // Assert
        var job = await _fixture.DbContext.Jobs.FindAsync(createResult.Id);
        job.Should().NotBeNull();
        job!.Status.Should().Be(JobListingStatus.Passive);
    }

    [Fact]
    public async Task UpdateJobListing_WhilePassive_ShouldUpdateFields()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        var createResult = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "DevOps Engineer", "Kubernetes deneyimli DevOps muhendisi araniyor",
            null, null, null, null, null, null));

        await _fixture.SendAsync(new PublishJobListingCommand(createResult.Id));
        await _fixture.SendAsync(new DeactivateJobListingCommand(createResult.Id));

        // Act
        var updateResult = await _fixture.SendAsync(new UpdateJobListingCommand(
            createResult.Id, "Senior DevOps Engineer",
            "AWS ve Kubernetes deneyimli Senior DevOps Engineer ariyoruz",
            "Esnek calisma", WorkTypeEnum.FullTime, 45000m, null, null, null));

        // Assert
        updateResult.PositionTitle.Should().Be("Senior DevOps Engineer");
        updateResult.Salary.Should().Be(45000m);
        updateResult.Benefits.Should().Be("Esnek calisma");
        updateResult.WorkType.Should().Be(WorkTypeEnum.FullTime);
    }

    [Fact]
    public async Task RepublishJobListing_ShouldSetActiveAndDecrementCreditsAgain()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        var createResult = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "QA Engineer", "Test muhendisi araniyor detayli aciklama",
            null, WorkTypeEnum.PartTime, 15000m, null, null, null));

        await _fixture.SendAsync(new PublishJobListingCommand(createResult.Id));
        await _fixture.SendAsync(new DeactivateJobListingCommand(createResult.Id));

        // Act
        var republishResult = await _fixture.SendAsync(new RepublishJobListingCommand(createResult.Id));

        // Assert
        republishResult.Status.Should().Be(JobListingStatus.Active);
        republishResult.PublishedAt.Should().NotBeNull();

        // Company had 2 credits; publish used 1, republish used another = 0 left
        var company = await _fixture.DbContext.Companies.FindAsync(companyId);
        company!.PublishingRightsCount.Should().Be(0);
    }

    [Fact]
    public async Task PublishThirdJob_ShouldFail_WhenNoCreditsLeft()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        // Create and publish first job (uses 1 credit)
        var job1 = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "Pozisyon 1", "Birinci pozisyon icin detayli aciklama",
            null, null, null, null, null, null));
        await _fixture.SendAsync(new PublishJobListingCommand(job1.Id));

        // Create and publish second job (uses 1 credit, now 0 left)
        var job2 = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "Pozisyon 2", "Ikinci pozisyon icin detayli aciklama",
            null, null, null, null, null, null));
        await _fixture.SendAsync(new PublishJobListingCommand(job2.Id));

        // Create third job
        var job3 = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "Pozisyon 3", "Ucuncu pozisyon icin detayli aciklama",
            null, null, null, null, null, null));

        // Act & Assert - should fail with no credits
        await Assert.ThrowsAsync<BusinessRuleException>(
            () => _fixture.SendAsync(new PublishJobListingCommand(job3.Id)));
    }

    public void Dispose()
    {
        _fixture.Dispose();
    }
}
