using KariyerAI.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KariyerAI.Domain.Entities;

public class ProhibitedWord : BaseEntity
{
    public string Word { get; set; } = default!;
    public DateTime CreatedAt { get; set; }
}

public class ProhibitedWordConfiguration : IEntityTypeConfiguration<ProhibitedWord>
{
    public void Configure(EntityTypeBuilder<ProhibitedWord> builder)
    {
        builder.HasKey(p => p.Id);

        builder.Property(p => p.Word)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(p => p.Word)
            .IsUnique();
    }
}
