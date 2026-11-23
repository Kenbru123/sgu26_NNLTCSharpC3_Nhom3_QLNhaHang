using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Domain.Entities
{
    // Chi tiết nguyên liệu nhập kho, lưu số lượng và đơn giá nhập của từng dòng phiếu.
    public class ChiTietPhieuNhap
    {
        public int MaChiTietNhap { get; set; }
        public int MaPhieuNhap { get; set; }
        public int MaNguyenLieu { get; set; }
        public decimal SoLuongNhap { get; set; }
        public decimal DonGiaNhap { get; set; }
    }
}
