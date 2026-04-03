using System.Security.Cryptography;
using KariyerAI.Application.Common.Interfaces;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace KariyerAI.Infrastructure.Auth;

public class PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100_000;

    public string HashPassword(string password)
    {
        var saltBytes = new byte[SaltSize];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(saltBytes);

        var hashBytes = KeyDerivation.Pbkdf2(
            password: password,
            salt: saltBytes,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: Iterations,
            numBytesRequested: HashSize);

        // salt + hash combined into single string
        var combined = new byte[SaltSize + HashSize];
        Buffer.BlockCopy(saltBytes, 0, combined, 0, SaltSize);
        Buffer.BlockCopy(hashBytes, 0, combined, SaltSize, HashSize);

        return Convert.ToBase64String(combined);
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        var combined = Convert.FromBase64String(hashedPassword);
        if (combined.Length != SaltSize + HashSize)
            return false;

        var saltBytes = new byte[SaltSize];
        Buffer.BlockCopy(combined, 0, saltBytes, 0, SaltSize);

        var hashBytes = KeyDerivation.Pbkdf2(
            password: password,
            salt: saltBytes,
            prf: KeyDerivationPrf.HMACSHA256,
            iterationCount: Iterations,
            numBytesRequested: HashSize);

        return CryptographicOperations.FixedTimeEquals(
            combined.AsSpan(SaltSize, HashSize), hashBytes);
    }
}
