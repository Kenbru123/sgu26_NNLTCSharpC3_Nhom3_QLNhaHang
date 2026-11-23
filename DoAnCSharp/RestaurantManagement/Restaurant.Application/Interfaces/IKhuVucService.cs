using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces;

// Hợp đồng quản lý khu vực phục vụ; kết quả xóa phản ánh khu vực còn bàn hay không.
public interface IKhuVucService
{
    Task<IReadOnlyList<KhuVucDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<KhuVucDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<KhuVucDto> CreateAsync(
        CreateKhuVucRequest request,
        CancellationToken cancellationToken);

    Task<KhuVucDto?> UpdateAsync(
        int id,
        UpdateKhuVucRequest request,
        CancellationToken cancellationToken);

    Task<KhuVucDeleteResult> DeleteAsync(
        int id,
        CancellationToken cancellationToken);
}

// Kết quả xóa khu vực để API trả về thông báo phù hợp với từng trường hợp.
public enum KhuVucDeleteResult
{
    Deleted,
    NotFound,
    HasTables
}
