using System;
using System.Collections.Generic;
using System.Text;
namespace Restaurant.Application.DTOs
{
    // Dữ liệu món ăn ghép thêm tên danh mục để Web/Desktop không phải truy vấn entity trực tiếp.
    public class MonAnDto
    {
        public int MaMon { get; set; }

        public string TenMon { get; set; } = string.Empty;

        public string? MoTa { get; set; }

        public decimal DonGia { get; set; }

        public string? HinhAnh { get; set; }

        public bool TrangThai { get; set; }

        public int MaDanhMuc { get; set; }

        public string TenDanhMuc { get; set; } = string.Empty;
    }
}
