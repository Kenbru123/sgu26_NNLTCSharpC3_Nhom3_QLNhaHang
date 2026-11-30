using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces;

// Hợp đồng tạo, tra cứu lịch sử khách hàng và xử lý yêu cầu đặt bàn của nhân viên.
public interface IDatBanService
{
    Task<DatBanResponse> CreateAsync(
        int customerId,
        CreateDatBanRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<DatBanTableOption>> GetAvailableTablesAsync(
        DateTime thoiGianDen,
        int soLuongKhach,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<DatBanResponse>> GetByCustomerIdAsync(
        int customerId,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<DatBanManagementResponse>> GetAllAsync(
        string? status,
        CancellationToken cancellationToken);

    Task<DatBanManagementResponse?> UpdateStatusAsync(
        int id,
        string status,
        CancellationToken cancellationToken);
}
