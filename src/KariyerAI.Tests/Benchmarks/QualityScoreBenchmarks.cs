using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using KariyerAI.Application.Services;
using KariyerAI.Application.Services.QualityRules;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;
using KariyerAI.Domain.Interfaces;
using Moq;

namespace KariyerAI.Tests.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class QualityScoreBenchmarks
{
    private QualityScoreCalculator _calculator = null!;
    private ICacheService _cacheService = null!;
    private Job _fullJob = null!;
    private Job _emptyJob = null!;
    private Job _mixedJob = null!;

    [GlobalSetup]
    public void Setup()
    {
        _calculator = new QualityScoreCalculator(new IQualityRule[]
        {
            new WorkTypeRule(),
            new SalaryRule(),
            new BenefitsRule(),
            new ProhibitedWordsRule()
        });

        var mock = new Mock<ICacheService>();
        mock.Setup(x => x.GetProhibitedWordsAsync())
            .ReturnsAsync(Enumerable.Empty<string>());
        _cacheService = mock.Object;

        _fullJob = new Job
        {
            Id = Guid.CreateVersion7(), CompanyId = Guid.CreateVersion7(),
            PositionTitle = "Dev", Description = "Desc",
            WorkType = WorkTypeEnum.FullTime, Salary = 30000m, Benefits = "Yemek"
        };

        _emptyJob = new Job
        {
            Id = Guid.CreateVersion7(), CompanyId = Guid.CreateVersion7(),
            PositionTitle = "Dev", Description = "Desc"
        };

        _mixedJob = new Job
        {
            Id = Guid.CreateVersion7(), CompanyId = Guid.CreateVersion7(),
            PositionTitle = "Dev", Description = "Desc",
            WorkType = WorkTypeEnum.FullTime, Benefits = "Yemek"
        };
    }

    [Benchmark(Baseline = true)]
    public Task<byte> Calculate_AllFields() => _calculator.CalculateAsync(_fullJob, _cacheService);

    [Benchmark]
    public Task<byte> Calculate_NoFields() => _calculator.CalculateAsync(_emptyJob, _cacheService);

    [Benchmark]
    public Task<byte> Calculate_Mixed() => _calculator.CalculateAsync(_mixedJob, _cacheService);
}
