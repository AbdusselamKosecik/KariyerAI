using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Order;
using KariyerAI.Application;
using KariyerAI.Application.Auth.Commands;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Application.JobListings.Commands;
using KariyerAI.Domain.Interfaces;
using KariyerAI.Infrastructure.Auth;
using KariyerAI.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace KariyerAI.Tests.Benchmarks;

[MemoryDiagnoser]
[Orderer(SummaryOrderPolicy.FastestToSlowest)]
[RankColumn]
[WarmupCount(3)]
[IterationCount(10)]
public class CommandPipelineBenchmarks
{
    private IServiceProvider _serviceProvider = default!;
    private int _counter;

    [GlobalSetup]
    public void Setup()
    {
        var services = new ServiceCollection();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseInMemoryDatabase($"Benchmark_{Guid.CreateVersion7()}"));

        services.AddApplication();

        services.Configure<JwtSettings>(opts =>
        {
            opts.Secret = "BenchmarkSecretKeyThatIsAtLeast32Characters!!";
            opts.Issuer = "Bench";
            opts.Audience = "Bench";
            opts.AccessTokenExpirationMinutes = 60;
            opts.RefreshTokenExpirationDays = 7;
        });

        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();
        services.AddScoped<IApplicationDbContext>(sp => sp.GetRequiredService<ApplicationDbContext>());

        var mockSearch = new Mock<ISearchService>();
        services.AddSingleton(mockSearch.Object);

        var mockCache = new Mock<ICacheService>();
        mockCache.Setup(c => c.GetProhibitedWordsAsync()).ReturnsAsync(new List<string>());
        services.AddSingleton(mockCache.Object);

        var mockAi = new Mock<IAiService>();
        services.AddSingleton(mockAi.Object);

        var mockCurrentUser = new Mock<ICurrentUser>();
        services.AddSingleton(mockCurrentUser.Object);

        services.AddLogging(b => b.SetMinimumLevel(LogLevel.None));
        services.AddHttpContextAccessor();

        _serviceProvider = services.BuildServiceProvider();
        _counter = 0;
    }

    [Benchmark(Baseline = true)]
    public async Task RegisterCommand()
    {
        var idx = Interlocked.Increment(ref _counter);
        using var scope = _serviceProvider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();
        await sender.Send(new RegisterCommand($"555{idx:D7}", $"Bench Firma {idx}", "Adres", "Test1234!"));
    }

    [Benchmark]
    public async Task CreateJobListingCommand()
    {
        var idx = Interlocked.Increment(ref _counter);
        using var scope = _serviceProvider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var auth = await sender.Send(new RegisterCommand($"666{idx:D7}", $"Job Firma {idx}", "Adres", "Test1234!"));
        await sender.Send(new CreateJobListingCommand(
            auth.Company.Id, "Test Pozisyon", "Test açıklama minimum on karakter",
            null, null, null, null, null, null));
    }

    [Benchmark]
    public async Task FullPublishFlow()
    {
        var idx = Interlocked.Increment(ref _counter);
        using var scope = _serviceProvider.CreateScope();
        var sender = scope.ServiceProvider.GetRequiredService<ISender>();

        var auth = await sender.Send(new RegisterCommand($"777{idx:D7}", $"Pub Firma {idx}", "Adres", "Test1234!"));
        var companyId = auth.Company.Id;

        var job = await sender.Send(new CreateJobListingCommand(
            companyId, "Yayın Pozisyon", "Test açıklama minimum on karakter yayın testi",
            "Yol, Yemek", KariyerAI.Domain.Enums.WorkTypeEnum.FullTime, 25000m, 34, null, null));

        await sender.Send(new PublishJobListingCommand(job.Id));
    }
}
