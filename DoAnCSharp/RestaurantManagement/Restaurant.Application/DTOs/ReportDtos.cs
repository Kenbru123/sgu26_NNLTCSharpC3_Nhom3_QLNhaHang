namespace Restaurant.Application.DTOs;

/// <summary>Doanh thu được tổng hợp theo từng tháng trong một năm.</summary>
public sealed record MonthlyRevenueDto(
    /// <summary>Năm thống kê.</summary>
    int Year,
    /// <summary>Tháng thống kê, từ 1 đến 12.</summary>
    int Month,
    /// <summary>Tổng doanh thu của tháng.</summary>
    decimal Revenue);

/// <summary>Món bán chạy và doanh thu tạo ra từ món đó.</summary>
public sealed record BestSellingDishDto(
    /// <summary>Mã món ăn.</summary>
    int MaMon,
    /// <summary>Tên món ăn.</summary>
    string TenMon,
    /// <summary>Tổng số lượng đã bán.</summary>
    int SoLuong,
    /// <summary>Doanh thu của món.</summary>
    decimal DoanhThu);
