using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Domain.Entities
{
    // Định lượng nguyên liệu cần dùng để chế biến một món ăn.
    public class CongThucMon
    {
        public int MaMon { get; set; }
        public int MaNguyenLieu { get; set; }
        public decimal DinhLuong { get; set; }
    }
}
