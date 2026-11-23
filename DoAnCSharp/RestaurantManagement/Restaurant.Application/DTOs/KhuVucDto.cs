namespace Restaurant.Application.DTOs;

// Dữ liệu khu vực trả về cho màn hình bố trí bàn trong nhà hàng.
public sealed record KhuVucDto(
    int MaKhuVuc,
    string TenKhuVuc,
    string? MoTa);
