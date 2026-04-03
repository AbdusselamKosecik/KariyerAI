using FluentAssertions;
using KariyerAI.Application.Auth.Commands;
using KariyerAI.Application.Companies.Commands;
using KariyerAI.Application.Companies.Queries;
using KariyerAI.Application.JobListings.Commands;
using KariyerAI.Domain.Enums;

namespace KariyerAI.Tests.Integration;

public class CompanyIntegrationTests : IDisposable
{
    private readonly TestFixture _fixture;

    public CompanyIntegrationTests()
    {
        _fixture = new TestFixture();
    }

    [Fact]
    public async Task Register_ShouldCreateCompany_WithDefaultCredits()
    {
        // Act
        var result = await _fixture.SendAsync(
            new RegisterCommand("5551110000", "Yeni Firma", "Adres 1", "sifre123"));

        // Assert
        result.Company.PublishingRightsCount.Should().Be(2);
        result.Company.AiCredits.Should().Be(50);
    }

    [Fact]
    public async Task UpdateCompany_ShouldUpdateFields()
    {
        // Arrange
        var registerResult = await _fixture.SendAsync(
            new RegisterCommand("5551110001", "Eski Isim", "Eski Adres", "sifre123"));
        var companyId = registerResult.Company.Id;

        // Act
        var updateResult = await _fixture.SendAsync(
            new UpdateCompanyCommand(companyId, "Yeni Isim", "Yeni Adres"));

        // Assert
        updateResult.CompanyName.Should().Be("Yeni Isim");
        updateResult.Address.Should().Be("Yeni Adres");
    }

    [Fact]
    public async Task AddListingCredits_ShouldSucceed()
    {
        // Arrange
        var registerResult = await _fixture.SendAsync(
            new RegisterCommand("5551110002", "Kredi Firma", "Adres", "sifre123"));
        var companyId = registerResult.Company.Id;

        // Act
        var result = await _fixture.SendAsync(new AddCreditsCommand(companyId, 5, "listing"));

        // Assert — credits updated via domain events (not testable in InMemory)
        result.Should().BeTrue();
    }

    [Fact]
    public async Task AddAiCredits_ShouldSucceed()
    {
        // Arrange
        var registerResult = await _fixture.SendAsync(
            new RegisterCommand("5551110003", "AI Firma", "Adres", "sifre123"));
        var companyId = registerResult.Company.Id;

        // Act
        var result = await _fixture.SendAsync(new AddCreditsCommand(companyId, 100, "ai"));

        // Assert — credits updated via domain events (not testable in InMemory)
        result.Should().BeTrue();
    }

    [Fact]
    public async Task GetDashboard_ShouldReturnCorrectCounts()
    {
        // Arrange
        var registerResult = await _fixture.SendAsync(
            new RegisterCommand("5551110004", "Dashboard Firma", "Adres", "sifre123"));
        var companyId = registerResult.Company.Id;

        // Create two draft job listings
        await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "Pozisyon 1", "Detayli aciklama burada yer alir", null,
            WorkTypeEnum.FullTime, 10000m, null, null, null));

        await _fixture.SendAsync(new CreateJobListingCommand(
            companyId, "Pozisyon 2", "Baska bir detayli aciklama burada", null,
            null, null, null, null, null));

        // Act
        var dashboard = await _fixture.SendAsync(new GetCompanyDashboardQuery(companyId));

        // Assert
        dashboard.CompanyName.Should().Be("Dashboard Firma");
        dashboard.DraftCount.Should().Be(2);
        dashboard.ActiveCount.Should().Be(0);
        dashboard.PassiveCount.Should().Be(0);
        dashboard.ExpiredCount.Should().Be(0);
        dashboard.PublishingRightsCount.Should().Be(2);
        dashboard.AiCredits.Should().Be(50);
    }

    public void Dispose()
    {
        _fixture.Dispose();
    }
}
