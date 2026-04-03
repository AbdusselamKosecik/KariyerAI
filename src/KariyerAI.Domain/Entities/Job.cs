using KariyerAI.Domain.Common;
using KariyerAI.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace KariyerAI.Domain.Entities;

public class Job : AuditableEntity
{
   
    public Guid CompanyId { get; set; }
    public string PositionTitle { get; set; } = default!;
    public string Description { get; set; } = default!;
    public JobListingStatus Status { get; set; }
    public byte QualityScore { get; set; }
    public string? Benefits { get; set; }
    public WorkTypeEnum? WorkType { get; set; }
    public decimal? Salary { get; set; }
    public DateTime? PublishedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public int ViewCount { get; set; }
    public int? ProvinceId { get; set; }
    public int? DistrictId { get; set; }
    public Guid? PositionId { get; set; }
    public string? ImageUrl { get; set; }
    public bool HasProhibitedWord { get; set; }
    public Guid? ParentId { get; set; }
    public Job? Parent { get; set; }

    public Company Company { get; set; } = default!;
    public Province? Province { get; set; }
    public District? District { get; set; }
    public Position? Position { get; set; }
}

public class JobListingConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.ToTable("Jobs");
        builder.HasKey(j => j.Id);

        builder.Property(j => j.PositionTitle)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(j => j.Description)
            .IsRequired();

        builder.Property(j => j.Salary)
            .HasPrecision(18, 2);

        builder.HasOne(j => j.Company)
            .WithMany(c => c.Jobs)
            .HasForeignKey(j => j.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(j => new { j.CompanyId, j.Status });

        builder.HasIndex(j => j.ExpiresAt);

        builder.HasOne(j => j.Parent)
            .WithMany()
            .HasForeignKey(j => j.ParentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.Property(j => j.HasProhibitedWord)
            .HasDefaultValue(false);
    }
}
