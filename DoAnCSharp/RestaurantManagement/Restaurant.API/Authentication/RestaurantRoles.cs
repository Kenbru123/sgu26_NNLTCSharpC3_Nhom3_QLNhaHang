namespace Restaurant.API.Authentication;

// Tên role dùng chung để khai báo quyền trên các endpoint của nhà hàng.
public static class RestaurantRoles
{
    /// <summary>Danh sách vai trò có quyền quản lý.</summary>
    public const string Manager = "QuanLy,Admin";
    /// <summary>Vai trò nhân viên vận hành nhà hàng.</summary>
    public const string Employee = "NhanVien";
    /// <summary>Các vai trò được phép truy cập nghiệp vụ quản lý chung.</summary>
    public const string ManagerOrEmployee = Manager + "," + Employee;
}
