using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Domain.Entities
{
    // Mô hình một bàn ăn trong khu vực nhà hàng; trạng thái cho biết bàn có thể được sử dụng hay không.
    public class BanAn
    {
        public int MaBan { get; set; }
        public int MaKhuVuc { get; set; }
        public string TenBan { get; set; } = string.Empty;
        public int SoCho { get; set; }
        public bool TrangThaiHoatDong { get; set; } = true;
        public KhuVuc KhuVuc { get; set; } = null!;
    }
}
