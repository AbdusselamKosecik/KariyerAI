using FluentAssertions;
using KariyerAI.Application.Auth.Commands;

namespace KariyerAI.Tests.Integration;

public class AuthIntegrationTests : IDisposable
{
    private readonly TestFixture _fixture;

    public AuthIntegrationTests()
    {
        _fixture = new TestFixture();
    }

    [Fact]
    public async Task Register_ShouldReturnAuthResponse_WithTokenAndCompany()
    {
        // Arrange & Act
        var result = await _fixture.SendAsync(
            new RegisterCommand("5551234567", "Test Firma", "Test Adres 123", "password123"));

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
        result.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
        result.Company.Should().NotBeNull();
        result.Company.CompanyName.Should().Be("Test Firma");
        result.Company.PhoneNumber.Should().Be("5551234567");
        result.Company.PublishingRightsCount.Should().Be(2);
        result.Company.AiCredits.Should().Be(50);
    }

    [Fact]
    public async Task Register_DuplicatePhone_ShouldThrowInvalidOperationException()
    {
        // Arrange
        await _fixture.SendAsync(new RegisterCommand("5559999999", "Firma A", "Adres A", "password123"));

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _fixture.SendAsync(new RegisterCommand("5559999999", "Firma B", "Adres B", "password456")));
    }

    [Fact]
    public async Task Login_WithCorrectPassword_ShouldReturnTokens()
    {
        // Arrange
        await _fixture.SendAsync(new RegisterCommand("5552223344", "Login Firma", "Login Adres", "sifre123"));

        // Act
        var result = await _fixture.SendAsync(new LoginCommand("5552223344", "sifre123"));

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
        result.Company.CompanyName.Should().Be("Login Firma");
    }

    [Fact]
    public async Task Login_WithWrongPassword_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        await _fixture.SendAsync(new RegisterCommand("5553334455", "Wrong Pass Firma", "Adres", "dogruSifre"));

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _fixture.SendAsync(new LoginCommand("5553334455", "yanlisSifre")));
    }

    [Fact]
    public async Task RefreshToken_ShouldReturnNewTokenPair()
    {
        // Arrange
        var registerResult = await _fixture.SendAsync(
            new RegisterCommand("5554445566", "Refresh Firma", "Adres", "sifre123"));
        var originalRefreshToken = registerResult.RefreshToken;

        // Act
        var result = await _fixture.SendAsync(new RefreshTokenCommand(originalRefreshToken));

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBe(originalRefreshToken);
        result.Company.CompanyName.Should().Be("Refresh Firma");
    }

    [Fact]
    public async Task RevokeToken_ShouldPreventReuse()
    {
        // Arrange
        var registerResult = await _fixture.SendAsync(
            new RegisterCommand("5555556677", "Revoke Firma", "Adres", "sifre123"));
        var refreshToken = registerResult.RefreshToken;

        // Revoke the token
        await _fixture.SendAsync(new RevokeTokenCommand(refreshToken));

        // Act & Assert - trying to use revoked token should throw
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _fixture.SendAsync(new RefreshTokenCommand(refreshToken)));
    }

    public void Dispose()
    {
        _fixture.Dispose();
    }
}
