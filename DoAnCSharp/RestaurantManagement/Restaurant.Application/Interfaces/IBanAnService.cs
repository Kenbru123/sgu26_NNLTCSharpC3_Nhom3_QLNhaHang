using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces;

// Định nghĩa truy vấn và thay đổi bàn ăn; service triển khai kiểm tra trạng thái sử dụng.
public interface IBanAnService
{
    Task<IReadOnlyList<BanAnDto>> GetAllAsync(
        int? maKhuVuc,
        bool? trangThaiHoatDong,
        string? search,
        CancellationToken cancellationToken);

    Task<BanAnDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<BanAnDto> CreateAsync(
        CreateBanAnRequest request,
        CancellationToken cancellationToken);

    Task<BanAnDto?> UpdateAsync(
        int id,
        UpdateBanAnRequest request,
        CancellationToken cancellationToken);

    Task<BanAnDto?> UpdateStatusAsync(
        int id,
        bool trangThaiHoatDong,
        CancellationToken cancellationToken);

    Task<BanAnDeleteResult> DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}

// Kết quả xóa bàn giúp API phân biệt không tìm thấy bàn và bàn đang được sử dụng.
public enum BanAnDeleteResult
{
    Deleted,
    NotFound,
    InUse
}
