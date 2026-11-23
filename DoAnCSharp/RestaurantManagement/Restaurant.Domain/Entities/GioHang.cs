using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Domain.Entities
{
    // Giỏ hàng gắn với khách hàng trong database và thời điểm giỏ được cập nhật gần nhất.
    public class GioHang
    {
        public int MaGioHang { get; set; }
        public int MaKhachHang { get; set; }
        public DateTime NgayCapNhat { get; set; }
    }
}
