namespace Restaurant.API.Authentication;

// Gom cấu hình phát hành JWT để controller tạo token đúng issuer/audience.
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public required string SigningKey { get; set; }

    public required string Issuer { get; set; }

    public required string Audience { get; set; }
}
