using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using KariyerAI.Domain.Entities;
using KariyerAI.Infrastructure.Auth;
using Microsoft.Extensions.Options;

namespace KariyerAI.Tests.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
public class TokenGenerationBenchmarks
{
    private TokenService _tokenService = default!;
    private Company _company = default!;
    private string _accessToken = default!;

    [GlobalSetup]
    public void Setup()
    {
        var settings = Options.Create(new JwtSettings
        {
            Secret = "BenchmarkSecretKeyThatIsAtLeast32Characters!!",
            Issuer = "BenchmarkIssuer",
            Audience = "BenchmarkAudience",
            AccessTokenExpirationMinutes = 60,
            RefreshTokenExpirationDays = 7
        });
        _tokenService = new TokenService(settings);
        _company = new Company
        {
            Id = Guid.CreateVersion7(),
            PhoneNumber = "5421234567",
            CompanyName = "Benchmark Firma"
        };
        _accessToken = _tokenService.GenerateAccessToken(_company);
    }

    [Benchmark(Baseline = true)]
    public string GenerateAccessToken() => _tokenService.GenerateAccessToken(_company);

    [Benchmark]
    public string GenerateRefreshToken() => _tokenService.GenerateRefreshToken();

    [Benchmark]
    public Guid? ValidateAndExtractUserId() => _tokenService.GetUserIdFromToken(_accessToken);
}
