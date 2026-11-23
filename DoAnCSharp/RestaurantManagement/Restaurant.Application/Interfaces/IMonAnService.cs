using System;
using System.Collections.Generic;
using System.Text;
using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces
{
    // Hợp đồng truy vấn danh sách món theo DTO cũ đang được một số màn hình sử dụng.
    public interface IMonAnService
    {
        Task<List<MonAnDto>> GetAllAsync();
    }
}
