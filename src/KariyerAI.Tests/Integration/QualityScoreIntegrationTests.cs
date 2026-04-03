using FluentAssertions;
using KariyerAI.Application.Auth.Commands;
using KariyerAI.Application.JobListings.Commands;
using KariyerAI.Domain.Enums;

namespace KariyerAI.Tests.Integration;

public class QualityScoreIntegrationTests : IDisposable
{
    private readonly TestFixture _fixture;

    public QualityScoreIntegrationTests()
    {
        _fixture = new TestFixture();
    }

    private async Task<Guid> RegisterCompanyAsync()
    {
        var phone = $"555{Random.Shared.Next(1000000, 9999999)}";
        var result = await _fixture.SendAsync(
            new RegisterCommand(phone, "Skor Firma", "Adres", "sifre123"));
        return result.Company.Id;
    }

    [Fact]
    public async Task JobWithAllFields_NoProhibitedWords_ShouldHaveMaxScore()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        // Act - job with all optional fields filled: WorkType, Salary, Benefits + no prohibited words
        var result = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId,
            "Yazilim Muhendisi",
            "Deneyimli yazilim muhendisi araniyor bu pozisyonda",
            "Yemek, Saglik Sigortasi, Prim",
            WorkTypeEnum.FullTime,
            30000m,
            null, null, null));

        // Assert - workType(1) + salary(1) + benefits(1) + noProhibitedWords(2) = 5
        result.QualityScore.Should().Be(5);
    }

    [Fact]
    public async Task JobWithNoOptionalFields_ShouldHaveLowerScore()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        // Act - job with no optional fields
        var result = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId,
            "Stajyer",
            "Stajyer araniyor bu pozisyon icin basvurun",
            null,   // no benefits
            null,   // no work type
            null,   // no salary
            null, null, null));

        // Assert - base 1 + noProhibitedWords(1) = 2
        result.QualityScore.Should().Be(2);
    }

    [Fact]
    public async Task JobWithProhibitedWordsInDescription_ShouldLosePoints()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        // Act - description contains "yasak" which is in the mocked prohibited words list
        var result = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId,
            "Pazarlama Uzmani",
            "Bu pozisyonda yasak olan islemler yapilmayacak detayli aciklama",
            "Yemek, Saglik",
            WorkTypeEnum.PartTime,
            20000m,
            null, null, null));

        // Assert - workType(1) + salary(1) + benefits(1) + noProhibitedWords(0) = 3
        result.QualityScore.Should().Be(3);
    }

    [Fact]
    public async Task JobWithProhibitedWordsInTitle_ShouldLosePoints()
    {
        // Arrange
        var companyId = await RegisterCompanyAsync();

        // Act - title contains "kotu" which is in the mocked prohibited words list
        var result = await _fixture.SendAsync(new CreateJobListingCommand(
            companyId,
            "kotu pozisyon basligi",
            "Normal bir aciklama burada yer almaktadir detayli",
            null,
            null,
            null,
            null, null, null));

        // Assert - noProhibitedWords(0) = 0
        result.QualityScore.Should().Be(0);
    }

    public void Dispose()
    {
        _fixture.Dispose();
    }
}
