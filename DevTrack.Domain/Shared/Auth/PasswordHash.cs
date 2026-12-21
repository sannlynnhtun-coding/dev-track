using System.Security.Cryptography;
namespace DevTrack.Domain.Shared.Auth;

public static class PasswordHash
{
    private const int SaltSize = 16;
    private const int PasswordIterations = 100000;
    private const int PasswordKeySize = 32;

    public static string HashPassword(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = DerivePasswordHash(password, salt);
        return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    private static byte[] DerivePasswordHash(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(
            password, salt, PasswordIterations, HashAlgorithmName.SHA256, PasswordKeySize);
    }

    public static bool VerifyPassword(string password, string storedHash)
    {
        var parts = storedHash.Split(':');
        if (parts.Length != 2)
        {
            return false;
        }

        try
        {
            var expectedHash = Convert.FromBase64String(parts[1]);
            var salt = Convert.FromBase64String(parts[0]);
            var actualHash = DerivePasswordHash(password, salt);
            return CryptographicOperations.FixedTimeEquals(expectedHash, actualHash);
        }
        catch (FormatException)
        {
            // Malformed stored hashes cannot authenticate a user.
            return false;
        }
    }
}
