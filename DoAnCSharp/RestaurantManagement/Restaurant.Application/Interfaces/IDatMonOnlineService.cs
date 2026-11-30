using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces;

// Hợp đồng quản lý đơn online, tra cứu đơn và cập nhật trạng thái giao hàng.
public interface IOnlineOrderService
{
    Task<IReadOnlyList<OnlineOrderResponse>> GetAllAsync(
        CancellationToken cancellationToken);

    Task<OnlineOrderResponse?> UpdateDeliveryStatusAsync(
        int id,
        string status,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<OnlineOrderResponse>> GetByCustomerIdAsync(
        int customerId,
        CancellationToken cancellationToken);

    Task<OnlineOrderResponse?> UpdateStatusAsync(
        int id,
        string status,
        CancellationToken cancellationToken);

    Task<OnlineOrderResponse> CreateAsync(
        CreateOnlineOrderRequest request,
        int? customerId,
        CancellationToken cancellationToken);

    Task<OnlineOrderResponse?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken);

    Task<OnlineOrderResponse?> LookupAsync(
        int orderId,
        string phoneNumber,
        CancellationToken cancellationToken);
}
