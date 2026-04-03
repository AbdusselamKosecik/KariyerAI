using KariyerAI.Domain.Common;
using KariyerAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KariyerAI.Domain.Entities;

public class ListingCreditTransaction : BaseEntity
{
    public Guid CompanyId { get; set; }
    public Guid? JobListingId { get; set; }
    public int Amount { get; set; }
    public CreditTransactionType TransactionType { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }

    public Company Company { get; set; } = default!;
    public Job? Job { get; set; }
}

public class ListingCreditTransactionConfiguration : IEntityTypeConfiguration<ListingCreditTransaction>
{
    public void Configure(EntityTypeBuilder<ListingCreditTransaction> builder)
    {
        builder.HasKey(l => l.Id);

        builder.HasOne(l => l.Company)
            .WithMany(c => c.ListingCreditTransactions)
            .HasForeignKey(l => l.CompanyId);

        builder.HasOne(l => l.Job)
            .WithMany()
            .HasForeignKey(l => l.JobListingId)
            .IsRequired(false);
    }
}
