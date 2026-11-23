namespace Restaurant.Application.DTOs;

// Danh tính tối thiểu của nhân viên đã xác thực để API tạo token và kiểm tra quyền.
public sealed record AuthenticatedUserDto(
    int MaTaiKhoan,
    string TenDangNhap,
    string VaiTro,
    int MaNhanVien);
