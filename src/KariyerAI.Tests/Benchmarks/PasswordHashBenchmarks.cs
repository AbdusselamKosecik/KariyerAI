using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using KariyerAI.Infrastructure.Auth;

namespace KariyerAI.Tests.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class PasswordHashBenchmarks
{
    private readonly PasswordHasher _hasher = new();
    private string _hash = default!;

    [GlobalSetup]
    public void Setup()
    {
        _hash = _hasher.HashPassword("Test1234!");
    }

    [Benchmark(Baseline = true)]
    public string HashPassword_Short() => _hasher.HashPassword("abc123");

    [Benchmark]
    public string HashPassword_Medium() => _hasher.HashPassword("Test1234!Password");

    [Benchmark]
    public string HashPassword_Long() => _hasher.HashPassword("VeryLongPasswordThatSomeoneWouldActuallyUse!@#$%12345");

    [Benchmark]
    public bool VerifyPassword_Correct() => _hasher.VerifyPassword("Test1234!", _hash);

    [Benchmark]
    public bool VerifyPassword_Wrong() => _hasher.VerifyPassword("WrongPassword!", _hash);
}
