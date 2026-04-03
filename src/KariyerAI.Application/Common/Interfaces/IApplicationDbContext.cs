using Microsoft.EntityFrameworkCore;
using KariyerAI.Domain.Entities;

namespace KariyerAI.Application.Common.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Company> Companies { get; }
    DbSet<Job> Jobs { get; }
    DbSet<ProhibitedWord> ProhibitedWords { get; }
    DbSet<Province> Provinces { get; }
    DbSet<District> Districts { get; }
    DbSet<Position> Positions { get; }
    DbSet<Benefit> Benefits { get; }
    DbSet<WorkType> WorkTypes { get; }
    DbSet<AiCreditTransaction> AiCreditTransactions { get; }
    DbSet<ListingCreditTransaction> ListingCreditTransactions { get; }
    DbSet<JobListingView> JobListingViews { get; }
    DbSet<RefreshToken> RefreshTokens { get; }
    DbSet<AdminUser> AdminUsers { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
