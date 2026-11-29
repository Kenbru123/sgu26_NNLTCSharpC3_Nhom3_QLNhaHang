using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces;

// Hợp đồng quản lý công thức và định lượng nguyên liệu của món ăn.
public interface ICongThucMonService
{
    Task<IReadOnlyList<CongThucMonDto>> GetByFoodAsync(
        int maMon,
        CancellationToken cancellationToken);

    Task<CongThucMonDto> CreateAsync(
        CreateCongThucMonRequest request,
        CancellationToken cancellationToken);

    Task<CongThucMonDto?> UpdateAsync(
        int maMon,
        int maNguyenLieu,
        UpdateCongThucMonRequest request,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(
        int maMon,
        int maNguyenLieu,
        CancellationToken cancellationToken);
}