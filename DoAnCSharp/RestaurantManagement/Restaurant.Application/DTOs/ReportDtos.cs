namespace Restaurant.Application.DTOs;

public sealed record MonthlyRevenueDto(
    int Year,
    int Month,
    decimal Revenue);

public sealed record BestSellingDishDto(
    int MaMon,
    string TenMon,
    int SoLuong,
    decimal DoanhThu);
