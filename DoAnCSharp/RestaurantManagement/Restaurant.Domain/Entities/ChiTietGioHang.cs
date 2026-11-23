using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Domain.Entities
{
    // Biểu diễn một món và số lượng của món đó trong giỏ hàng được lưu ở database.
    public class ChiTietGioHang
    {
        public int MaChiTietGioHang { get; set; }
        public int MaGioHang { get; set; }
        public int MaMon { get; set; }
        public int SoLuong { get; set; } = 1;
    }
}
