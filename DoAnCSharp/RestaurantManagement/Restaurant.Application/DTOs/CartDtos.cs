using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs;

public sealed record CartItemDto(
    int MaMon,
    int SoLuong);

public sealed record UpdateCartItemRequest(
    [property: Range(1, int.MaxValue)] int SoLuong);
