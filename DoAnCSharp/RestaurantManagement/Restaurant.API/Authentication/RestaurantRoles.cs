namespace Restaurant.API.Authentication;

// Tên role dùng chung để khai báo quyền trên các endpoint của nhà hàng.
public static class RestaurantRoles
{
    public const string Manager = "QuanLy,Admin";
    public const string Employee = "NhanVien";
    public const string ManagerOrEmployee = Manager + "," + Employee;
}
