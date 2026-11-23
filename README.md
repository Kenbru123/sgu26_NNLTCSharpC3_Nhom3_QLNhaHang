# Hệ thống quản lý nhà hàng — Nhóm 3

Đồ án xây dựng hệ thống quản lý hoạt động nhà hàng, gồm API nghiệp vụ, website dành cho khách hàng và ứng dụng desktop dành cho nhân viên/quản lý.

## Thành viên

- Nguyễn Xuân Hậu Thành 3124411278
- Lưu Lương Mạnh Dũng 3124411053
- Nguyễn Thành Đại 3124411061
- Lê Đăng Tiến 3124411311

## Thành phần

| Project | Vai trò |
| --- | --- |
| `Restaurant.API` | REST API, xác thực JWT và nghiệp vụ nhà hàng |
| `Restaurant.Web` | Website khách hàng dùng ASP.NET Core MVC (Controllers/Views) |
| `Restaurant.Admin` | Ứng dụng quản trị Windows Forms |
| `Restaurant.Application` | DTO, interface và hợp đồng nghiệp vụ |
| `Restaurant.Domain` | Entity và mô hình miền |
| `Restaurant.Infrastructure` | EF Core, SQL Server và triển khai dịch vụ |

Các luồng hiện có gồm đăng ký/đăng nhập khách hàng, thực đơn, giỏ hàng và đặt món online, đặt bàn, quản lý bàn/khu vực, xử lý đơn hàng, kho, tài khoản và ghi nhận thanh toán tại nhà hàng.

## Yêu cầu môi trường

- Windows 10/11.
- .NET 10 SDK.
- Visual Studio 2026 hoặc PowerShell.
- SQL Server 2022 cài tại máy, hoặc Docker Desktop để chạy SQL Server bằng Compose.
- Công cụ `dotnet-ef` phiên bản 10 nếu cần cập nhật database bằng dòng lệnh.

## Nội dung

- Hướng dẫn chạy code được ghi vào \DoAnCSharp\Readme.md
- Báo cáo và phân công được ghi vào file https://docs.google.com/document/d/1ZcKLcwhShEFrGhW9Y1wNWWz7NAtVX_igYd8NHSDqtV4/edit?usp=sharing
- Source code của nhóm nằm ở https://github.com/Kenbru123/sgu26_NNLTCSharpC3_Nhom3_QLNhaHang.git

