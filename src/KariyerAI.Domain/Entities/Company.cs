using KariyerAI.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KariyerAI.Domain.Entities;

public class Company : AuditableEntity
{
    public string PhoneNumber { get; set; } = default!;
    public string CompanyName { get; set; } = default!;
    public string Address { get; set; } = default!;
    public int PublishingRightsCount { get; set; } = 2;
    public int AiCredits { get; set; } = 50;
    public string PasswordHash { get; set; } = string.Empty;
    public string? LogoUrl { get; set; }
    public ICollection<Job> Jobs { get; set; } = new List<Job>();
    public ICollection<AiCreditTransaction> AiCreditTransactions { get; set; } = new List<AiCreditTransaction>();
    public ICollection<ListingCreditTransaction> ListingCreditTransactions { get; set; } = new List<ListingCreditTransaction>();
}

public class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.PhoneNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(c => c.PhoneNumber)
            .IsUnique();

        builder.Property(c => c.CompanyName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.Address)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(c => c.PublishingRightsCount)
            .HasDefaultValue(2);

        builder.Property(c => c.AiCredits)
            .HasDefaultValue(50);

    }
}
