using KariyerAI.Application.Common.Interfaces;
using KariyerAI.Domain.Common;
using KariyerAI.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Infrastructure.Persistence;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    private readonly IMediator? _mediator;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, IMediator? mediator = null)
        : base(options)
    {
        _mediator = mediator;
    }

    public DbSet<Company> Companies => Set<Company>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<ProhibitedWord> ProhibitedWords => Set<ProhibitedWord>();
    public DbSet<Province> Provinces => Set<Province>();
    public DbSet<District> Districts => Set<District>();
    public DbSet<Position> Positions => Set<Position>();
    public DbSet<Benefit> Benefits => Set<Benefit>();
    public DbSet<WorkType> WorkTypes => Set<WorkType>();
    public DbSet<AiCreditTransaction> AiCreditTransactions => Set<AiCreditTransaction>();
    public DbSet<ListingCreditTransaction> ListingCreditTransactions => Set<ListingCreditTransaction>();
    public DbSet<JobListingView> JobListingViews => Set<JobListingView>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<AdminUser> AdminUsers => Set<AdminUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Company).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        var utcNow = DateTime.UtcNow;

        // 1. Audit
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = utcNow;
                    break;
                case EntityState.Modified:
                    entry.Entity.UpdatedAt = utcNow;
                    break;
            }
        }

        // 2. Registry'den event'leri topla (save öncesi — state'ler doğru)
        var domainEvents = new List<IDomainEvent>();
        if (_mediator != null)
        {
            foreach (var entry in ChangeTracker.Entries())
            {
                domainEvents.AddRange(DomainEventRegistry.Instance.Resolve(entry.Entity, entry.State));
            }
        }

        // 3. Save
        int changed;
        try
        {
            changed = await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            foreach (var entry in ex.Entries)
            {
                var entityType = entry.Entity.GetType().Name;
                var state = entry.State;
                var keyValues = entry.Properties
                    .Where(p => p.Metadata.IsPrimaryKey())
                    .Select(p => $"{p.Metadata.Name}={p.CurrentValue}")
                    .ToList();

                System.Diagnostics.Debug.WriteLine(
                    $"[ConcurrencyError] Entity: {entityType}, State: {state}, Keys: [{string.Join(", ", keyValues)}]");
            }
            throw;
        }

        // 4. Dispatch
        if (_mediator != null && domainEvents.Count > 0)
        {
            foreach (var domainEvent in domainEvents)
            {
                await _mediator.Publish(domainEvent, cancellationToken);
            }
        }

        return changed;
    }
}
