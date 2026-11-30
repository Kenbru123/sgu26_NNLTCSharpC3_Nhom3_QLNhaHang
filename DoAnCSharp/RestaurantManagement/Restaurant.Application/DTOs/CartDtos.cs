using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs;

/// <summary>Đại diện cho một dòng món ăn đang được lưu trong giỏ hàng.</summary>
public sealed record CartItemDto(
    /// <summary>Mã món ăn trong thực đơn.</summary>
    int MaMon,
    /// <summary>Số lượng món khách muốn đặt.</summary>
    int SoLuong);

/// <summary>Request dùng để thay đổi số lượng của một món trong giỏ hàng.</summary>
public sealed record UpdateCartItemRequest(
    /// <summary>Số lượng mới, phải lớn hơn hoặc bằng 1.</summary>
    [param: Range(1, int.MaxValue)] int SoLuong);
