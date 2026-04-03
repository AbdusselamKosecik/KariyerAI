using KariyerAI.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KariyerAI.Domain.Entities;

public class JobListingView : BaseEntity
{
    public Guid JobListingId { get; set; }
    public DateTime ViewedAt { get; set; }
    public string? IpAddress { get; set; }

    public Job Job { get; set; } = default!;
}

public class JobListingViewConfiguration : IEntityTypeConfiguration<JobListingView>
{
    public void Configure(EntityTypeBuilder<JobListingView> builder)
    {
        builder.HasKey(v => v.Id);

        builder.HasOne(v => v.Job)
            .WithMany()
            .HasForeignKey(v => v.JobListingId);

        builder.HasIndex(v => v.JobListingId);
    }
}
