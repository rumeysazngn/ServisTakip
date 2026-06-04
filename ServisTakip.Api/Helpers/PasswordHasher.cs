using System.Security.Cryptography;
using System.Text;

namespace ServisTakip.Api.Helpers;

public static class PasswordHasher
{
    public static string Hash(string password)
    {
        using var sha256 = SHA256.Create();

        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = sha256.ComputeHash(bytes);

        return Convert.ToBase64String(hashBytes);
    }

    public static bool Verify(string password, string passwordHash)
    {
        var hash = Hash(password);
        return hash == passwordHash;
    }
}