using System.ComponentModel.DataAnnotations;

namespace Restaurant.Application.DTOs;

// Request tạo/cập nhật khu vực; giới hạn độ dài được kiểm tra ở tầng API.
public sealed record CreateKhuVucRequest
{
    [Required, StringLength(100)]
    public required string TenKhuVuc { get; init; }

    [StringLength(255)]
    public string? MoTa { get; init; }
}

public sealed record UpdateKhuVucRequest
{
    [Required, StringLength(100)]
    public required string TenKhuVuc { get; init; }

    [StringLength(255)]
    public string? MoTa { get; init; }
}
