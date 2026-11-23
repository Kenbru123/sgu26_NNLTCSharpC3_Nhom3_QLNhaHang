using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Domain.Entities
{
    // Phiếu ghi nhận một lần nhập nguyên liệu vào kho và nhân viên thực hiện.
    public class PhieuNhapKho
    {
        public int MaPhieuNhap { get; set; }
        public int MaNhanVien { get; set; }
        public DateTime ThoiGianNhap { get; set; }
        public string TrangThai { get; set; } = "Nhap";
        public string? GhiChu { get; set; }
    }
}
