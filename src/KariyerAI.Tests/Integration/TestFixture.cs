using KariyerAI.Application;
using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Enums;
using KariyerAI.Domain.Interfaces;
using KariyerAI.Infrastructure.Auth;
using KariyerAI.Infrastructure.Persistence;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;

namespace KariyerAI.Tests.Integration;

/// <summary>
/// Test DbContext that fixes InMemory provider issues:
/// 1. Skips domain event dispatching (null mediator) to avoid side effects during save.
/// 2. Fixes entity state for newly-added entities discovered via navigation fix-up.
///    EF Core marks entities with non-default keys as Modified when discovered through
///    DetectChanges(), but the InMemory provider can't update entities that were never inserted.
/// </summary>
internal class TestApplicationDbContext : ApplicationDbContext
{
    public TestApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options, null) // pass null mediator to skip domain event dispatch
    {
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        FixNewEntityStates();

        // base = ApplicationDbContext.SaveChangesAsync (mediator=null → skips DomainEventRegistry)
        var result = await base.SaveChangesAsync(cancellationToken);

        TrackSavedEntities();
        return result;
    }

    private readonly HashSet<(Type Type, object Key)> _savedEntities = new();

    /// <summary>
    /// Track which entities have been saved so we can distinguish truly new entities
    /// from entities that EF incorrectly marks as Modified during navigation fix-up.
    /// </summary>
    private void TrackSavedEntities()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Added || entry.State == EntityState.Modified || entry.State == EntityState.Unchanged)
            {
                var key = entry.Property("Id").CurrentValue;
                if (key != null)
                {
                    _savedEntities.Add((entry.Entity.GetType(), key));
                }
            }
        }
    }

    private void FixNewEntityStates()
    {
        var modifiedEntries = ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Modified)
            .ToList();

        foreach (var entry in modifiedEntries)
        {
            var key = entry.Property("Id").CurrentValue;
            if (key != null && !_savedEntities.Contains((entry.Entity.GetType(), key)))
            {
                // Entity was never saved before - it's newly discovered via navigation fix-up
                entry.State = EntityState.Added;
            }
        }
    }
}

public class TestFixture : IDisposable
{
    private readonly ServiceProvider _rootProvider;
    public ApplicationDbContext DbContext { get; }

    public TestFixture()
    {
        var services = new ServiceCollection();

        var dbName = $"KariyerAI_Test_{Guid.NewGuid()}";

        // Use TestApplicationDbContext (no domain event dispatching) to avoid InMemory issues
        var dbContextOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(dbName)
            .Options;

        var dbContext = new TestApplicationDbContext(dbContextOptions);
        DbContext = dbContext;

        // Register the singleton DbContext for all interfaces
        services.AddSingleton<ApplicationDbContext>(dbContext);
        services.AddSingleton<IApplicationDbContext>(dbContext);

        // MediatR + Application services
        services.AddApplication();

        // Auth services
        services.Configure<JwtSettings>(opts =>
        {
            opts.Secret = "TestSecretKeyThatIsAtLeast32Characters!!";
            opts.Issuer = "TestIssuer";
            opts.Audience = "TestAudience";
            opts.AccessTokenExpirationMinutes = 60;
            opts.RefreshTokenExpirationDays = 7;
        });
        services.AddScoped<ITokenService, TokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        // Mock external services
        var mockSearch = new Mock<ISearchService>();
        mockSearch.Setup(s => s.IndexJobListingAsync(It.IsAny<Job>())).Returns(Task.CompletedTask);
        mockSearch.Setup(s => s.RemoveJobListingAsync(It.IsAny<Guid>())).Returns(Task.CompletedTask);
        services.AddSingleton(mockSearch.Object);

        var mockCache = new Mock<ICacheService>();
        mockCache.Setup(c => c.GetProhibitedWordsAsync()).ReturnsAsync(new List<string> { "yasak", "kotu" });
        services.AddSingleton(mockCache.Object);

        var mockAi = new Mock<IAiService>();
        mockAi.Setup(a => a.SendPromptAsync(It.IsAny<string>(), It.IsAny<string>())).ReturnsAsync("AI edited content");
        services.AddSingleton(mockAi.Object);

        // Mock ICurrentUser
        var mockCurrentUser = new Mock<ICurrentUser>();
        mockCurrentUser.Setup(u => u.IsAuthenticated).Returns(true);
        services.AddSingleton(mockCurrentUser.Object);

        // Logging
        services.AddLogging(b => b.AddDebug().SetMinimumLevel(LogLevel.Warning));

        // HttpContextAccessor mock
        services.AddHttpContextAccessor();

        _rootProvider = services.BuildServiceProvider();
    }

    public ISender GetSender() => _rootProvider.GetRequiredService<ISender>();

    public async Task<TResponse> SendAsync<TResponse>(IRequest<TResponse> request)
    {
        var sender = _rootProvider.GetRequiredService<ISender>();
        return await sender.Send(request);
    }

    public async Task SendAsync(IRequest request)
    {
        var sender = _rootProvider.GetRequiredService<ISender>();
        await sender.Send(request);
    }

    public void Dispose()
    {
        DbContext.Database.EnsureDeleted();
        DbContext.Dispose();
        _rootProvider.Dispose();
    }
}
