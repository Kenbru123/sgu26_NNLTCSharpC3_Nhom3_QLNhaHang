using System.Data;
using Microsoft.EntityFrameworkCore;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Services;

// Lập/cập nhật hóa đơn, chốt số tiền thanh toán và theo dõi giao hàng.
public sealed class PaymentService : IPaymentService
{
    private readonly RestaurantDbContext _context;

    public PaymentService(RestaurantDbContext context)
    {
        _context = context;
    }

    public async Task<HoaDonDto?> GetInvoiceAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        var invoice = await _context.HoaDons
            .AsNoTracking()
            .SingleOrDefaultAsync(
                item => item.MaDonHang == orderId,
                cancellationToken);

        if (invoice is null)
        {
            return null;
        }

        return new HoaDonDto(
            invoice.MaHoaDon,
            invoice.MaDonHang,
            invoice.MaNhanVienLap,
            invoice.ThoiGianLap,
            invoice.ThoiGianThanhToan,
            invoice.TienHang,
            invoice.PhiGiaoChot,
            invoice.TyLeVAT,
            invoice.TienVAT,
            invoice.TongThanhToan,
            invoice.PhuongThucThanhToan,
            invoice.TrangThaiThanhToan);
    }

    public async Task<HoaDonDto> CreateOrUpdateInvoiceAsync(
        int orderId,
        int employeeId,
        PaymentInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        if (orderId <= 0 || employeeId <= 0)
        {
            throw new ArgumentException("Mã đơn hàng và nhân viên phải lớn hơn 0.");
        }

        if (string.IsNullOrWhiteSpace(request.PhuongThucThanhToan))
        {
            throw new ArgumentException("Vui lòng chọn phương thức thanh toán.");
        }

        var paymentMethod = request.PhuongThucThanhToan.Trim();
        if (paymentMethod is not ("TienMat" or "ChuyenKhoan" or "The"))
        {
            throw new ArgumentException("Phương thức thanh toán không hợp lệ.");
        }

        if (request.TyLeVAT is < 0 or > 100 ||
            decimal.Round(request.TyLeVAT, 2) != request.TyLeVAT)
        {
            throw new ArgumentException(
                "VAT phải nằm trong khoảng 0-100% và có tối đa 2 chữ số thập phân.");
        }

        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var order = await _context.DonHangs
            .SingleOrDefaultAsync(
                item => item.MaDonHang == orderId,
                cancellationToken);

        if (order is null)
        {
            throw new KeyNotFoundException("Đơn hàng không tồn tại.");
        }

        if (order.TrangThaiDon is "DaHuy" or "HoanThanh")
        {
            throw new InvalidOperationException("Không thể thanh toán đơn đã hủy hoặc đã hoàn tất.");
        }

        var hasItems = await _context.ChiTietDonHangs
            .AnyAsync(item => item.MaDonHang == orderId, cancellationToken);

        if (!hasItems)
        {
            throw new InvalidOperationException("Không thể thanh toán đơn chưa có món.");
        }

        // Tính tiền hàng từ các dòng chi tiết trong database, không nhận tổng tiền từ client.
        // Công thức tiền hàng: tổng của (số lượng từng món × đơn giá tại thời điểm đặt).
        // Giá được đọc từ chi tiết đơn trong database để client không thể tự sửa tổng tiền.
        var subtotal = await _context.ChiTietDonHangs
            .Where(item => item.MaDonHang == orderId)
            .SumAsync(
                item => (decimal?)(item.SoLuong * item.DonGia),
                cancellationToken) ?? 0m;

        // Công thức tiền VAT: tiền hàng × tỷ lệ VAT / 100, làm tròn 2 chữ số thập phân.
        var vatAmount = decimal.Round(
            subtotal * request.TyLeVAT / 100m,
            2,
            MidpointRounding.AwayFromZero);

        var invoice = await _context.HoaDons
            .SingleOrDefaultAsync(
                item => item.MaDonHang == orderId,
                cancellationToken);

        if (invoice?.TrangThaiThanhToan == "DaThanhToan")
        {
            throw new InvalidOperationException("Đơn hàng đã được thanh toán, không thể thanh toán lần nữa.");
        }

        if (invoice is null)
        {
            invoice = new HoaDon
            {
                MaDonHang = orderId,
                MaNhanVienLap = employeeId,
                ThoiGianLap = DateTime.UtcNow
            };
            _context.HoaDons.Add(invoice);
        }

        var now = DateTime.UtcNow;
        invoice.MaNhanVienLap = employeeId;
        invoice.ThoiGianLap = invoice.ThoiGianLap == default
            ? now
            : invoice.ThoiGianLap;
        invoice.ThoiGianThanhToan = now;
        invoice.TienHang = subtotal;
        invoice.PhiGiaoChot = order.LoaiDon == "OnlineGiaoHang" ? order.PhiGiao : 0m;
        invoice.TyLeVAT = request.TyLeVAT;
        invoice.TienVAT = vatAmount;
        // Công thức tổng thanh toán: tiền hàng + phí giao hàng đã chốt + tiền VAT.
        invoice.TongThanhToan = subtotal + invoice.PhiGiaoChot + vatAmount;
        invoice.PhuongThucThanhToan = paymentMethod;
        invoice.TrangThaiThanhToan = "DaThanhToan";

        // Đồng bộ trạng thái đơn sau thanh toán; đơn giao hàng bắt đầu ở trạng thái chờ lấy.
        order.TrangThaiDon = "DaThanhToan";
        if (order.LoaiDon == "OnlineGiaoHang" &&
            string.IsNullOrWhiteSpace(order.TrangThaiGiao))
        {
            order.TrangThaiGiao = "ChoLayHang";
        }

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return new HoaDonDto(
            invoice.MaHoaDon,
            invoice.MaDonHang,
            invoice.MaNhanVienLap,
            invoice.ThoiGianLap,
            invoice.ThoiGianThanhToan,
            invoice.TienHang,
            invoice.PhiGiaoChot,
            invoice.TyLeVAT,
            invoice.TienVAT,
            invoice.TongThanhToan,
            invoice.PhuongThucThanhToan,
            invoice.TrangThaiThanhToan);
    }

    public async Task<HoaDonDto?> UpdateDeliveryStatusAsync(
        int orderId,
        string trangThaiGiao,
        CancellationToken cancellationToken)
    {
        var validStatuses = new[]
        {
            "ChoLayHang",
            "DangGiao",
            "DaGiao",
            "DaNhan",
            "HoanTat"
        };

        var normalized = trangThaiGiao?.Trim();
        if (string.IsNullOrWhiteSpace(normalized) ||
            !validStatuses.Contains(normalized))
        {
            throw new ArgumentException("Trạng thái giao hàng không hợp lệ.");
        }

        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);

        var order = await _context.DonHangs
            .SingleOrDefaultAsync(
                item => item.MaDonHang == orderId,
                cancellationToken);

        if (order is null)
        {
            return null;
        }

        if (order.LoaiDon != "OnlineGiaoHang")
        {
            throw new ArgumentException(
                "Chỉ đơn hàng giao tận nơi mới có thể cập nhật trạng thái giao hàng.");
        }

        var invoice = await _context.HoaDons
            .SingleOrDefaultAsync(item => item.MaDonHang == orderId, cancellationToken);
        if (invoice?.TrangThaiThanhToan != "DaThanhToan")
        {
            throw new InvalidOperationException(
                "Chỉ đơn hàng đã thanh toán mới được cập nhật trạng thái giao hàng.");
        }

        var statusOrder = new Dictionary<string, int>
        {
            ["ChoLayHang"] = 0,
            ["DangGiao"] = 1,
            ["DaGiao"] = 2,
            ["DaNhan"] = 3,
            ["HoanTat"] = 4
        };
        var currentStatus = string.IsNullOrWhiteSpace(order.TrangThaiGiao)
            ? "ChoLayHang"
            : order.TrangThaiGiao;
        if (statusOrder.TryGetValue(currentStatus, out var currentOrder) &&
            statusOrder[normalized] < currentOrder)
        {
            throw new InvalidOperationException(
                "Trạng thái giao hàng không được quay ngược.");
        }

        order.TrangThaiGiao = normalized;
        if (normalized is "DaNhan" or "HoanTat")
        {
            order.TrangThaiDon = "HoanTat";
        }

        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return await GetInvoiceAsync(orderId, cancellationToken);
    }
}
