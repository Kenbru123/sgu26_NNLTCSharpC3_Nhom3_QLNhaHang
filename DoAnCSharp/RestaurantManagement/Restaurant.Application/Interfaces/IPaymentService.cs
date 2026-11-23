using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces;

// Hợp đồng lập hóa đơn/ghi nhận thanh toán tại nhà hàng và cập nhật trạng thái giao hàng.
public interface IPaymentService
{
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
