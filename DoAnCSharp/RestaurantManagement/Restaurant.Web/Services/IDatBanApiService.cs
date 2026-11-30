using Restaurant.Application.DTOs;

namespace Restaurant.Web.Services;

// Hợp đồng tạo và truy vấn lịch sử đặt bàn của khách.
public interface IDatBanApiService
{
    Task<DatBanResponse> CreateAsync(
        CreateDatBanRequest request,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<DatBanTableOption>> GetAvailableTablesAsync(
        DateTime thoiGianDen,
        int soLuongKhach,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<DatBanResponse>> GetMyReservationsAsync(
        CancellationToken cancellationToken);
}
