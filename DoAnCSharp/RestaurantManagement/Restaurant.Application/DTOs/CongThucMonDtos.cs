using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs;

// Dữ liệu quản lý định lượng nguyên liệu theo từng món ăn.
public sealed record CongThucMonDto(
    int MaMon,
    string TenMon,
    int MaNguyenLieu,
    string TenNguyenLieu,
    string DonViTinh,
    decimal DinhLuong);

public sealed record CreateCongThucMonRequest
{
    [Range(1, int.MaxValue)]
    public int MaMon { get; init; }

    [Range(1, int.MaxValue)]
    public int MaNguyenLieu { get; init; }

    [Range(typeof(decimal), "0.001", "999999999")]
    public decimal DinhLuong { get; init; }
}

public sealed record UpdateCongThucMonRequest
{
    [Range(typeof(decimal), "0.001", "999999999")]
    public decimal DinhLuong { get; init; }
}