using FluentAssertions;
using KariyerAI.Infrastructure.Auth;

namespace KariyerAI.Tests.Infrastructure;

public class PasswordHasherTests
{
    private readonly PasswordHasher _hasher = new();

    [Fact]
    public void HashPassword_ReturnsNonEmptyHash()
    {
        var hash = _hasher.HashPassword("Test1234!");
        hash.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void VerifyPassword_CorrectPassword_ReturnsTrue()
    {
        var hash = _hasher.HashPassword("Test1234!");
        _hasher.VerifyPassword("Test1234!", hash).Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_WrongPassword_ReturnsFalse()
    {
        var hash = _hasher.HashPassword("Test1234!");
        _hasher.VerifyPassword("WrongPassword!", hash).Should().BeFalse();
    }

    [Fact]
    public void HashPassword_DifferentPasswords_ProduceDifferentHashes()
    {
        var hash1 = _hasher.HashPassword("Password1");
        var hash2 = _hasher.HashPassword("Password2");
        hash1.Should().NotBe(hash2);
    }

    [Fact]
    public void HashPassword_SamePassword_ProducesDifferentHashes()
    {
        var hash1 = _hasher.HashPassword("Test1234!");
        var hash2 = _hasher.HashPassword("Test1234!");
        hash1.Should().NotBe(hash2); // different salt each time
    }
}
