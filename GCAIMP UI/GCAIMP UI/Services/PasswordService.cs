using System.Security.Cryptography;

namespace GCAIMP_UI.Services;

/// <summary>Salted PBKDF2 password hashing. Only the hash string is stored in the database.</summary>
public class PasswordService
{
    private const int SaltSize = 16;
    private const int KeySize = 32;
    private const int Iterations = 100_000;

    public string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
        return $"v1.{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
    }

    public bool Verify(string password, string? stored)
    {
        if (string.IsNullOrEmpty(stored)) return false;
        var parts = stored.Split('.');
        if (parts.Length != 4 || parts[0] != "v1" || !int.TryParse(parts[1], out int iterations)) return false;
        try
        {
            byte[] salt = Convert.FromBase64String(parts[2]);
            byte[] expected = Convert.FromBase64String(parts[3]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException)
        {
            return false;
        }
    }

    /// <summary>Returns null when the password is acceptable, otherwise the reason and how to fix it.</summary>
    public static string? Validate(string? password)
    {
        if (string.IsNullOrEmpty(password))
            return "Password cannot be empty. Enter a password of at least 8 characters with a letter and a number.";
        if (password.Length < 8)
            return "Password is too short. Use at least 8 characters.";
        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            return "Password is too weak. Include at least one letter and one number.";
        return null;
    }

    /// <summary>Random password that always satisfies <see cref="Validate"/>.</summary>
    public static string Generate()
    {
        const string letters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz";
        const string digits = "23456789";
        const string all = letters + digits;
        var chars = new List<char>
        {
            letters[RandomNumberGenerator.GetInt32(letters.Length)],
            digits[RandomNumberGenerator.GetInt32(digits.Length)],
        };
        while (chars.Count < 10) chars.Add(all[RandomNumberGenerator.GetInt32(all.Length)]);
        return new string(chars.OrderBy(_ => RandomNumberGenerator.GetInt32(int.MaxValue)).ToArray());
    }
}
