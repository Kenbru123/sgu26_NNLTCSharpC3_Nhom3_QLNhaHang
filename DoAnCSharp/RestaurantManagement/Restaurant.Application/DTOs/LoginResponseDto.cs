namespace Restaurant.Application.DTOs;

// JWT và thông tin nhân viên trả về cho desktop sau khi đăng nhập thành công.
public sealed record LoginResponseDto(
    string AccessToken,
    DateTimeOffset ExpiresAt,
    string TenDangNhap,
    string VaiTro);
