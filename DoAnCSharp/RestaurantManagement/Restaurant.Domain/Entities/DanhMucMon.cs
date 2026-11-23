using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Domain.Entities
{
    // Nhóm các món trên thực đơn; một danh mục có thể chứa nhiều món ăn.
    public class DanhMucMon
    {
        public int MaDanhMuc { get; set; }

        public string TenDanhMuc { get; set; } = string.Empty;

        public string? MoTa { get; set; }
        public bool TrangThai { get; set; } = true;

        public ICollection<MonAn> MonAns { get; set; }
            = new List<MonAn>();
    }
}