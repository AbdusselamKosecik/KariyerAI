using FluentAssertions;
using KariyerAI.Application.Services;
using KariyerAI.Application.Services.QualityRules;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using KariyerAI.Domain.Interfaces;
using Moq;

namespace KariyerAI.Tests.Domain;

public class QualityScoreTests
{
    private readonly Mock<ICacheService> _cacheServiceMock = new();

    public QualityScoreTests()
    {
        _cacheServiceMock
            .Setup(x => x.GetProhibitedWordsAsync())
            .ReturnsAsync(Enumerable.Empty<string>());
    }

    private static QualityScoreCalculator CreateCalculator(IEnumerable<IQualityRule>? rules = null)
    {
        return new QualityScoreCalculator(rules ?? new IQualityRule[]
        {
            new WorkTypeRule(),
            new SalaryRule(),
            new BenefitsRule(),
            new ProhibitedWordsRule()
        });
    }

    private static Job CreateJob(
        WorkTypeEnum? workType = null,
        decimal? salary = null,
        string? benefits = null)
    {
        return new Job
        {
            Id = Guid.CreateVersion7(),
            CompanyId = Guid.CreateVersion7(),
            PositionTitle = "Test Position",
            Description = "Test Description",
            Status = JobListingStatus.Draft,
            WorkType = workType,
            Salary = salary,
            Benefits = benefits
        };
    }

    [Fact]
    public async Task Calculate_AllFieldsPresent_NoProhibitedWords_Returns5()
    {
        var calculator = CreateCalculator();
        var job = CreateJob(WorkTypeEnum.FullTime, 30000m, "Yemek karti");

        var score = await calculator.CalculateAsync(job, _cacheServiceMock.Object);

        score.Should().Be(5); // 1+1+1+2=5
    }

    [Fact]
    public async Task Calculate_NoOptionalFields_NoProhibitedWords_Returns2()
    {
        var calculator = CreateCalculator();
        var job = CreateJob();

        var score = await calculator.CalculateAsync(job, _cacheServiceMock.Object);

        score.Should().Be(2); // 0+0+0+2=2
    }

    [Fact]
    public async Task Calculate_AllFields_HasProhibitedWords_Returns3()
    {
        _cacheServiceMock
            .Setup(x => x.GetProhibitedWordsAsync())
            .ReturnsAsync(new[] { "test" });

        var calculator = CreateCalculator();
        var job = CreateJob(WorkTypeEnum.FullTime, 30000m, "Yemek karti");

        var score = await calculator.CalculateAsync(job, _cacheServiceMock.Object);

        score.Should().Be(3); // 1+1+1+0=3
        job.HasProhibitedWord.Should().BeTrue();
    }

    [Fact]
    public async Task Calculate_NoFields_HasProhibitedWords_Returns0()
    {
        _cacheServiceMock
            .Setup(x => x.GetProhibitedWordsAsync())
            .ReturnsAsync(new[] { "test" });

        var calculator = CreateCalculator();
        var job = CreateJob();

        var score = await calculator.CalculateAsync(job, _cacheServiceMock.Object);

        score.Should().Be(0); // 0+0+0+0=0
    }

    [Fact]
    public async Task Calculate_OnlyWorkType_NoProhibitedWords_Returns3()
    {
        var calculator = CreateCalculator();
        var job = CreateJob(workType: WorkTypeEnum.FullTime);

        var score = await calculator.CalculateAsync(job, _cacheServiceMock.Object);

        score.Should().Be(3); // 1+0+0+2=3
    }

    [Fact]
    public async Task Calculate_OnlySalary_NoProhibitedWords_Returns3()
    {
        var calculator = CreateCalculator();
        var job = CreateJob(salary: 20000m);

        var score = await calculator.CalculateAsync(job, _cacheServiceMock.Object);

        score.Should().Be(3); // 0+1+0+2=3
    }

    [Fact]
    public async Task Calculate_OnlyBenefits_NoProhibitedWords_Returns3()
    {
        var calculator = CreateCalculator();
        var job = CreateJob(benefits: "Yemek karti");

        var score = await calculator.CalculateAsync(job, _cacheServiceMock.Object);

        score.Should().Be(3); // 0+0+1+2=3
    }

    [Fact]
    public async Task Calculate_CustomRuleSet_OnlyCountsRegisteredRules()
    {
        var calculator = CreateCalculator(new IQualityRule[] { new WorkTypeRule(), new SalaryRule() });
        var job = CreateJob(WorkTypeEnum.FullTime, 30000m, "Yemek karti");

        var score = await calculator.CalculateAsync(job, _cacheServiceMock.Object);

        score.Should().Be(2); // Only WorkType(1) + Salary(1)
    }
}
