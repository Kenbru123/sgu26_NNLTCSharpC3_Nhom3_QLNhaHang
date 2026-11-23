using Restaurant.Application.DTOs;

namespace Restaurant.Web.Services;

// Hợp đồng các thao tác hồ sơ và mật khẩu khách hàng qua API.
public interface ICustomerAccountApiService
{
    Task<CustomerProfileResponse> GetProfileAsync(CancellationToken cancellationToken);

    Task<CustomerProfileResponse> UpdateProfileAsync(
        UpdateCustomerProfileRequest request,
        CancellationToken cancellationToken);

    Task ChangePasswordAsync(
        ChangeCustomerPasswordRequest request,
        CancellationToken cancellationToken);
}
