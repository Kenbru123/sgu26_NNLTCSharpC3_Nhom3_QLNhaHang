using Restaurant.Application.DTOs.Account;

namespace Restaurant.Application.Interfaces;

// Hợp đồng nghiệp vụ quản lý tài khoản nhân viên: tạo, phân quyền, khóa và đổi mật khẩu.
public interface IAccountService
{
    Task<IReadOnlyList<EmployeeAccountResponse>> GetEmployeeAccountsAsync(
        CancellationToken cancellationToken = default);

    Task<AccountResult> CreateEmployeeAccountAsync(
        CreateEmployeeAccountRequest request,
        CancellationToken cancellationToken = default);

    Task<AccountResult> CreateAdminAccountAsync(
        CreateAdminAccountRequest request,
        CancellationToken cancellationToken = default);

    Task<AccountResult> UpdateRoleAsync(
        int accountId,
        UpdateRoleRequest request,
        CancellationToken cancellationToken = default);

    Task<AccountResult> UpdateEmployeeProfileAsync(
        int accountId,
        UpdateEmployeeProfileRequest request,
        CancellationToken cancellationToken = default);

    Task<AccountResult> UpdateStatusAsync(
        int accountId,
        UpdateAccountStatusRequest request,
        CancellationToken cancellationToken = default);

    Task<AccountResult> ChangePasswordAsync(
        int accountId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken = default);
}
