using Restaurant.Application.DTOs;

namespace Restaurant.Web.Models;

// View model tính thành tiền từng dòng và tổng giỏ từ giá món, số lượng.
public sealed record CartLineViewModel(
    int FoodId,
    int Quantity,
    MonAnDto? Food)
{
    // Công thức thành tiền dòng giỏ hàng: đơn giá món × số lượng đặt.
    public decimal LineTotal => Food is null ? 0m : Food.DonGia * Quantity;
}

public sealed class CartViewModel
{
    public required IReadOnlyList<CartLineViewModel> Items { get; init; }

    // Công thức tổng giỏ hàng: cộng thành tiền của tất cả dòng món hợp lệ.
    public decimal Total => Items.Sum(item => item.LineTotal);
}
