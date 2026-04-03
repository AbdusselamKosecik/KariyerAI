using FluentAssertions;
using KariyerAI.Domain.Entities;
using KariyerAI.Domain.Enums;

namespace KariyerAI.Tests.Domain;

public class JobTests
{
    [Fact]
    public void NewJob_Status_DefaultIsDraft()
    {
        var job = new Job();
        job.Status.Should().Be(JobListingStatus.Draft);
    }

    [Fact]
    public void NewJob_StatusValue_IsZero()
    {
        var job = new Job();
        ((int)job.Status).Should().Be(0);
    }

    [Fact]
    public void NewJob_ViewCount_IsZero()
    {
        var job = new Job();
        job.ViewCount.Should().Be(0);
    }

    [Fact]
    public void NewJob_QualityScore_IsZero()
    {
        var job = new Job();
        job.QualityScore.Should().Be(0);
    }
}
