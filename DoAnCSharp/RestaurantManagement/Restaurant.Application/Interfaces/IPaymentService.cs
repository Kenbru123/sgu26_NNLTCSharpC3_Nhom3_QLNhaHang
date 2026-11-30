using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces;

/// <summary>
/// Cung cấp các thao tác lập hóa đơn, ghi nhận thanh toán và cập nhật giao hàng.
///
/// Quy tắc tính tiền chi tiết được triển khai trong PaymentService.
/// </summary>
public interface IPaymentService
{
    /// <summary>Lấy hóa đơn hiện tại của đơn hàng.</summary>
    Task<HoaDonDto?> GetInvoiceAsync(int orderId, CancellationToken cancellationToken);

    Task<HoaDonDto> CreateOrUpdateInvoiceAsync(
        int orderId,
        int employeeId,
        PaymentInvoiceRequest request,
        CancellationToken cancellationToken);

    Task<HoaDonDto?> UpdateDeliveryStatusAsync(
        int orderId,
        string trangThaiGiao,
        CancellationToken cancellationToken);
}
