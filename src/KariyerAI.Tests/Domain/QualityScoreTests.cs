using FluentAssertions;
using KariyerAI.Domain.ValueObjects;

namespace KariyerAI.Tests.Domain;

public class QualityScoreTests
{
    [Fact]
    public void Calculate_AllFieldsPresent_NoProhibitedWords_Returns5()
    {
        var score = QualityScore.Calculate(true, true, true, true);
        score.Should().Be(5); // 1+1+1+2=5
    }

    [Fact]
    public void Calculate_NoOptionalFields_NoProhibitedWords_Returns2()
    {
        var score = QualityScore.Calculate(false, false, false, true);
        score.Should().Be(2); // 0+0+0+2=2
    }

    [Fact]
    public void Calculate_AllFields_HasProhibitedWords_Returns3()
    {
        var score = QualityScore.Calculate(true, true, true, false);
        score.Should().Be(3); // 1+1+1+0=3
    }

    [Fact]
    public void Calculate_NoFields_HasProhibitedWords_Returns0()
    {
        var score = QualityScore.Calculate(false, false, false, false);
        score.Should().Be(0); // 0+0+0+0=0
    }

    [Theory]
    [InlineData(true, false, false, true, 3)]   // 1+0+0+2=3
    [InlineData(false, true, false, true, 3)]   // 0+1+0+2=3
    [InlineData(false, false, true, true, 3)]   // 0+0+1+2=3
    [InlineData(true, true, false, false, 2)]   // 1+1+0+0=2
    [InlineData(true, false, true, false, 2)]   // 1+0+1+0=2
    [InlineData(false, false, false, false, 0)] // 0+0+0+0=0
    [InlineData(true, true, true, true, 5)]     // 1+1+1+2=5
    public void Calculate_VariousCombinations_ReturnsExpectedScore(
        bool hasWorkType, bool hasSalary, bool hasBenefits, bool hasNoProhibited, byte expected)
    {
        var score = QualityScore.Calculate(hasWorkType, hasSalary, hasBenefits, hasNoProhibited);
        score.Should().Be(expected);
    }
}
