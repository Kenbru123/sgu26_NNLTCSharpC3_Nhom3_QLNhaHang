using Restaurant.Application.DTOs;

namespace Restaurant.Web.Services;

// Hợp đồng tạo đơn online, xem lịch sử đăng nhập và tra cứu đơn khách.
public interface IOnlineOrderApiService
{
    Task<OnlineOrderResponse> CreateAsync(
        CreateOnlineOrderRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<OnlineOrderResponse>> GetMyOrdersAsync(
        CancellationToken cancellationToken);

    Task<IReadOnlyList<OnlineOrderResponse>?> LookupAsync(
        GuestOrderLookupRequest request,
        CancellationToken cancellationToken);
}
