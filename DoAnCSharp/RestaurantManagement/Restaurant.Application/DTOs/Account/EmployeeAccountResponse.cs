namespace Restaurant.Application.DTOs.Account;

// Dữ liệu tài khoản nhân viên trả về cho giao diện quản trị; không chứa mật khẩu.
public sealed class EmployeeAccountResponse
{
    public int AccountId { get; init; }
    public int EmployeeId { get; init; }
    public string UserName { get; init; } = string.Empty;
    public string FullName { get; init; } = string.Empty;
    public string? PhoneNumber { get; init; }
    public DateOnly? BirthDate { get; init; }
    public int RoleId { get; init; }
    public string RoleName { get; init; } = string.Empty;
    public bool IsActive { get; init; }
    public DateTime? LastLoginUtc { get; init; }
}
