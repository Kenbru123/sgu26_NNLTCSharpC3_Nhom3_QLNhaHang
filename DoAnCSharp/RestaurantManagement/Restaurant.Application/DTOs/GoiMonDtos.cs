using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs;

// DTO và request phục vụ quy trình gọi món tại bàn, cập nhật bếp và thanh toán tại quầy.
public sealed record GoiMonBanDto(
    int MaBan,
    string TenKhuVuc,
    string TenBan,
    int? MaDonHang,
    string? TrangThaiPhieu)
{
    public string TenHienThi =>
        $"{TenKhuVuc} - {TenBan}" +
        (MaDonHang is null ? string.Empty : $" (phiếu #{MaDonHang})");
}

public sealed record GoiMonDanhMucDto(
    int MaDanhMuc,
    string TenDanhMuc);

public sealed record GoiMonMonAnDto(
    int MaMon,
    string TenMon,
    string TenDanhMuc,
    decimal DonGia);

public sealed record GoiMonPhieuDto(
    int MaDonHang,
    int MaBan,
    string TenBan,
    DateTime ThoiGianTao,
    string TrangThaiDon,
    int SoMon,
    decimal TongTien);

public sealed record GoiMonChiTietDto(
    int MaChiTietDonHang,
    int MaMon,
    string TenMon,
    int SoLuong,
    decimal DonGia,
    decimal ThanhTien,
    string? GhiChuMon,
    string TrangThaiCheBien,
    DateTime? ThoiGianBatDau,
    DateTime? ThoiGianHoanThanh);

/// <summary>Thông tin một món đang chờ hoặc đang được bếp chế biến.</summary>
public sealed record GoiMonCheBienDto(
    int MaDonHang,
    int MaChiTietDonHang,
    string TenBan,
    DateTime ThoiGianTao,
    string TenMon,
    int SoLuong,
    string? GhiChuMon,
    string TrangThaiCheBien,
    DateTime? ThoiGianBatDau,
    DateTime? ThoiGianHoanThanh);

public sealed record GoiMonPhieuChiTietDto(
    GoiMonPhieuDto Phieu,
    IReadOnlyList<GoiMonChiTietDto> MonAn,
    string? GhiChu);

public sealed record TaoPhieuGoiMonRequest(int MaBan, string? GhiChu);

public sealed record CapNhatPhieuGoiMonRequest(string? GhiChu);

public sealed record ThemMonVaoPhieuRequest(
    [property: Range(1, int.MaxValue)] int MaMon,
    [property: Range(1, int.MaxValue)] int SoLuong,
    string? GhiChuMon);

public sealed record CapNhatSoLuongMonRequest(
    [property: Range(1, int.MaxValue)] int SoLuong);

public sealed record CapNhatTrangThaiPhieuRequest(
    string TrangThaiDon,
    string? TrangThaiGiao = null);

public sealed record ThanhToanPhieuRequest(
    string PhuongThucThanhToan,
    [property: Range(typeof(decimal), "0", "100")] decimal TyLeVAT);

public sealed record CapNhatTrangThaiMonRequest(string TrangThaiCheBien);
