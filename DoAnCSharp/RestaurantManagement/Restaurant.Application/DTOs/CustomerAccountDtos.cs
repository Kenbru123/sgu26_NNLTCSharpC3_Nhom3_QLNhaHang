using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs;

// Thông tin hồ sơ khách hàng trả về cho website sau khi API xác thực quyền sở hữu.
public sealed record CustomerProfileResponse(
    int CustomerId,
    string UserName,
    string HoTen,
    string SDT,
    string? Email);

// Dữ liệu khách hàng được phép chỉnh sửa; DataAnnotations được API kiểm tra tự động.
public sealed record UpdateCustomerProfileRequest
{
    [Required, StringLength(100)]
    public required string HoTen { get; init; }

    [Required, StringLength(20)]
    public required string SDT { get; init; }

    [EmailAddress, StringLength(150)]
    public string? Email { get; init; }
}

// Request đổi mật khẩu yêu cầu xác minh mật khẩu hiện tại trước khi cập nhật.
public sealed record ChangeCustomerPasswordRequest
{
    [Required]
    public required string MatKhauHienTai { get; init; }

    [Required, MinLength(6), StringLength(200)]
    public required string MatKhauMoi { get; init; }
}

// Kết quả rút gọn cho các thao tác hồ sơ và mật khẩu khách hàng.
public sealed record AccountOperationResult(bool Succeeded, string? Error = null);
