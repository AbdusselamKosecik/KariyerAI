using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using KariyerAI.Domain.ValueObjects;

namespace KariyerAI.Tests.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class QualityScoreBenchmarks
{
    [Benchmark(Baseline = true)]
    public byte Calculate_AllTrue() => QualityScore.Calculate(true, true, true, true);

    [Benchmark]
    public byte Calculate_AllFalse() => QualityScore.Calculate(false, false, false, false);

    [Benchmark]
    public byte Calculate_Mixed() => QualityScore.Calculate(true, false, true, false);

    [Benchmark]
    public byte Calculate_OnlyProhibited() => QualityScore.Calculate(false, false, false, true);

    [Benchmark]
    public byte Calculate_AllCombinations()
    {
        byte total = 0;
        for (int i = 0; i < 16; i++)
        {
            total += QualityScore.Calculate(
                (i & 1) != 0,
                (i & 2) != 0,
                (i & 4) != 0,
                (i & 8) != 0);
        }
        return total;
    }
}
