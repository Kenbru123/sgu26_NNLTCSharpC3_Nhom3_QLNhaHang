using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs;

// Dữ liệu khách gửi lên khi tạo yêu cầu đặt bàn.
public sealed record CreateDatBanRequest
{
    [Required]
    public DateTime ThoiGianDen { get; init; }

    [Range(1, 100)]
    public int SoLuongKhach { get; init; }

    [Range(1, int.MaxValue)]
    public int? MaBan { get; init; }

    [StringLength(500)]
    public string? GhiChu { get; init; }
}

public sealed record DatBanTableOption(
    int MaBan,
    string TenBan,
    string TenKhuVuc,
    int SoCho);

// Thông tin lịch sử đặt bàn dành cho chính khách hàng tạo yêu cầu.
public sealed record DatBanResponse(
    int MaDatBan,
    string? TenBan,
    string? TenKhuVuc,
    DateTime ThoiGianTao,
    DateTime ThoiGianDen,
    DateTime ThoiGianKetThucDuKien,
    int SoLuongKhach,
    string TrangThai,
    string? GhiChu);

// Bản chi tiết dành cho nhân viên quản lý và xác nhận các yêu cầu đặt bàn.
public sealed record DatBanManagementResponse(
    int MaDatBan,
    string HoTenKhachHang,
    string SoDienThoaiKhachHang,
    string? TenBan,
    string? TenKhuVuc,
    DateTime ThoiGianTao,
    DateTime ThoiGianDen,
    DateTime ThoiGianKetThucDuKien,
    int SoLuongKhach,
    string TrangThai,
    string? GhiChu);

// Request thay đổi trạng thái đặt bàn sau khi nhân viên xử lý.
public sealed record UpdateDatBanStatusRequest
{
    [Required]
    public required string TrangThai { get; init; }
}
