using FluentAssertions;
using KariyerAI.Domain.Entities;

namespace KariyerAI.Tests.Domain;

public class CompanyTests
{
    [Fact]
    public void NewCompany_PublishingRightsCount_DefaultIs2()
    {
        var company = new Company();
        company.PublishingRightsCount.Should().Be(2);
    }

    [Fact]
    public void NewCompany_AiCredits_DefaultIs50()
    {
        var company = new Company();
        company.AiCredits.Should().Be(50);
    }

    [Fact]
    public void NewCompany_Jobs_IsEmptyCollection()
    {
        var company = new Company();
        company.Jobs.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void NewCompany_AiCreditTransactions_IsEmptyCollection()
    {
        var company = new Company();
        company.AiCreditTransactions.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void NewCompany_ListingCreditTransactions_IsEmptyCollection()
    {
        var company = new Company();
        company.ListingCreditTransactions.Should().NotBeNull().And.BeEmpty();
    }

    [Fact]
    public void NewCompany_PasswordHash_IsEmptyString()
    {
        var company = new Company();
        company.PasswordHash.Should().BeEmpty();
    }

}
