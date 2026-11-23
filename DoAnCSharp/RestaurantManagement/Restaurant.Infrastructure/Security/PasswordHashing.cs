using System.Security.Cryptography;

namespace Restaurant.Infrastructure.Security;

// Băm mật khẩu bằng PBKDF2-SHA256 với salt ngẫu nhiên; không lưu mật khẩu gốc.
public static class PasswordHashing
{
    private const int Iterations = 310_000;
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const string Prefix = "PBKDF2-SHA256";

    public static string Hash(string password)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltSize);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            Iterations,
            HashAlgorithmName.SHA256,
            HashSize);

        return $"{Prefix}${Iterations}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
    }

    public static bool Verify(string password, string encodedHash)
    {
        // Đọc định dạng hash đã lưu và từ chối dữ liệu sai cấu trúc trước khi so sánh.
        var parts = encodedHash.Split('$');
        if (parts.Length != 4 ||
            parts[0] != Prefix ||
            !int.TryParse(parts[1], out var iterations) ||
            iterations is < 100_000 or > 1_000_000 ||
            !TryDecode(parts[2], out var salt) ||
            !TryDecode(parts[3], out var expectedHash) ||
            salt.Length < SaltSize ||
            expectedHash.Length != HashSize)
        {
            return false;
        }

        var actualHash = Rfc2898DeriveBytes.Pbkdf2(
            password,
            salt,
            iterations,
            HashAlgorithmName.SHA256,
            expectedHash.Length);
        // So sánh thời gian cố định để hạn chế rò rỉ thông tin qua thời gian xử lý.
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }

    private static bool TryDecode(string value, out byte[] bytes)
    {
        try
        {
            bytes = Convert.FromBase64String(value);
            return true;
        }
        catch (FormatException)
        {
            bytes = [];
            return false;
        }
    }
}
