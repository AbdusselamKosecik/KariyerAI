using KariyerAI.Domain.Common;
using KariyerAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KariyerAI.Domain.Entities;

public class AiCreditTransaction : BaseEntity
{
    public Guid CompanyId { get; set; }
    public int Amount { get; set; }
    public CreditTransactionType TransactionType { get; set; }
    public AiFeatureType? FeatureType { get; set; }
    public string? Description { get; set; }
    public string? AiPrompt { get; set; }
    public string? AiResponse { get; set; }
    public DateTime CreatedAt { get; set; }

    public Company Company { get; set; } = default!;
}

public class AiCreditTransactionConfiguration : IEntityTypeConfiguration<AiCreditTransaction>
{
    public void Configure(EntityTypeBuilder<AiCreditTransaction> builder)
    {
        builder.HasKey(a => a.Id);

        builder.HasOne(a => a.Company)
            .WithMany(c => c.AiCreditTransactions)
            .HasForeignKey(a => a.CompanyId);

        builder.HasIndex(a => a.CompanyId);
    }
}
