using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs.Account;

// Dữ liệu API cần để tạo tài khoản quản trị cùng hồ sơ nhân viên liên kết.
public sealed class CreateAdminAccountRequest
{
    [Required, StringLength(80, MinimumLength = 1)]
    public string UserName { get; set; } = string.Empty;

    [Required, StringLength(200, MinimumLength = 12)]
    public string Password { get; set; } = string.Empty;

    [Required, StringLength(120, MinimumLength = 1)]
    public string FullName { get; set; } = string.Empty;

    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    public DateOnly? BirthDate { get; set; }
}
