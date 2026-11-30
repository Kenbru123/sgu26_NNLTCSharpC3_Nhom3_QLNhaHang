using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Restaurant.API.Authentication;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Infrastructure.Data;

namespace Restaurant.API.Controllers;

/// <summary>API tra cứu hóa đơn, chốt thanh toán, báo cáo doanh thu và giao hàng.</summary>
[ApiController]
[Authorize(Roles = RestaurantRoles.ManagerOrEmployee)]
[Route("api/thanh-toan")]
public sealed class ThanhToanController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly RestaurantDbContext _context;

    public ThanhToanController(
        IPaymentService paymentService,
        RestaurantDbContext context)
    {
        _paymentService = paymentService;
        _context = context;
    }

    /// <summary>Lấy doanh thu của ngày hiện tại theo múi giờ Việt Nam.</summary>
    [HttpGet("doanh-thu-hom-nay")]
    [Authorize(Policy = "ManagementOnly")]
    public async Task<ActionResult<decimal>> GetTodayRevenue(
    CancellationToken cancellationToken)
    {
    // Xác định ngày hiện tại theo múi giờ Việt Nam (UTC+7).
    var todayVietnam = DateTime.UtcNow.AddHours(7).Date;
    var startUtc = todayVietnam.AddHours(-7);
    var endUtc = startUtc.AddDays(1);

    // Chỉ tính hóa đơn thực sự đã thanh toán.
    var revenue = await _context.HoaDons
        .AsNoTracking()
        .Where(invoice =>
            invoice.TrangThaiThanhToan == "DaThanhToan" &&
            invoice.ThoiGianThanhToan >= startUtc &&
            invoice.ThoiGianThanhToan < endUtc)
        .SumAsync(invoice => (decimal?)invoice.TongThanhToan,
            cancellationToken) ?? 0m;

    return Ok(revenue);
    }

    [HttpGet("doanh-thu-theo-thang")]
    [Authorize(Policy = "ManagementOnly")]
    public async Task<ActionResult<IReadOnlyList<MonthlyRevenueDto>>> GetMonthlyRevenue(
        [FromQuery] int year,
        CancellationToken cancellationToken)
    {
        if (year is < 2000 or > 2100)
        {
            return BadRequest(new ProblemDetails { Title = "Năm báo cáo không hợp lệ." });
        }

        var startUtc = new DateTime(year, 1, 1).AddHours(-7);
        var endUtc = startUtc.AddYears(1);
        var revenue = await _context.HoaDons
            .AsNoTracking()
            .Where(invoice =>
                invoice.TrangThaiThanhToan == "DaThanhToan" &&
                invoice.ThoiGianThanhToan >= startUtc &&
                invoice.ThoiGianThanhToan < endUtc)
            .Select(invoice => new
            {
                invoice.ThoiGianThanhToan,
                invoice.TongThanhToan
            })
            .ToListAsync(cancellationToken);

        return Ok(revenue
            .GroupBy(invoice => new
            {
                Year = invoice.ThoiGianThanhToan!.Value.AddHours(7).Year,
                Month = invoice.ThoiGianThanhToan!.Value.AddHours(7).Month
            })
            .OrderBy(item => item.Key.Month)
            .Select(item => new MonthlyRevenueDto(
                item.Key.Year,
                item.Key.Month,
                item.Sum(invoice => invoice.TongThanhToan)))
            .ToList());
    }

    [HttpGet("mon-ban-chay")]
    [Authorize(Policy = "ManagementOnly")]
    public async Task<ActionResult<IReadOnlyList<BestSellingDishDto>>> GetBestSellingDishes(
        [FromQuery] int year,
        [FromQuery] int month,
        [FromQuery] int take = 10,
        CancellationToken cancellationToken = default)
    {
        if (year is < 2000 or > 2100 || month is < 1 or > 12 || take is < 1 or > 100)
        {
            return BadRequest(new ProblemDetails { Title = "Tham số báo cáo không hợp lệ." });
        }

        var startUtc = new DateTime(year, month, 1).AddHours(-7);
        var endUtc = startUtc.AddMonths(1);
        var result = await (
                from detail in _context.ChiTietDonHangs.AsNoTracking()
                join order in _context.DonHangs.AsNoTracking()
                    on detail.MaDonHang equals order.MaDonHang
                join invoice in _context.HoaDons.AsNoTracking()
                    on order.MaDonHang equals invoice.MaDonHang
                join dish in _context.MonAns.AsNoTracking()
                    on detail.MaMon equals dish.MaMon
                where invoice.TrangThaiThanhToan == "DaThanhToan" &&
                      invoice.ThoiGianThanhToan >= startUtc &&
                      invoice.ThoiGianThanhToan < endUtc
                group detail by new { dish.MaMon, dish.TenMon }
                into dishGroup
                orderby dishGroup.Sum(item => item.SoLuong) descending
                select new BestSellingDishDto(
                    dishGroup.Key.MaMon,
                    dishGroup.Key.TenMon,
                    dishGroup.Sum(item => item.SoLuong),
                    dishGroup.Sum(item => item.SoLuong * item.DonGia)))
            .Take(take)
            .ToListAsync(cancellationToken);

        return Ok(result);
    }
    [HttpGet("don-hang/{orderId:int}")]
    public async Task<ActionResult<HoaDonDto>> GetInvoice(
        int orderId,
        CancellationToken cancellationToken)
    {
        var invoice = await _paymentService.GetInvoiceAsync(orderId, cancellationToken);
        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpPost("don-hang/{orderId:int}")]
    public async Task<ActionResult<HoaDonDto>> CreateOrUpdateInvoice(
        int orderId,
        PaymentInvoiceRequest request,
        CancellationToken cancellationToken)
    {
        if (!int.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var accountId))
        {
            return Unauthorized();
        }

        try
        {
            var employee = await GetEmployeeIdAsync(accountId, cancellationToken);
            var invoice = await _paymentService.CreateOrUpdateInvoiceAsync(
                orderId,
                employee,
                request,
                cancellationToken);
            return Ok(invoice);
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails { Title = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpPatch("don-hang/{orderId:int}/trang-thai-giao")]
    public async Task<ActionResult<HoaDonDto>> UpdateDeliveryStatus(
        int orderId,
        [FromBody] string trangThaiGiao,
        CancellationToken cancellationToken)
    {
        try
        {
            var invoice = await _paymentService.UpdateDeliveryStatusAsync(
                orderId,
                trangThaiGiao,
                cancellationToken);
            return invoice is null ? NotFound() : Ok(invoice);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails { Title = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails { Title = exception.Message });
        }
    }

    private async Task<int> GetEmployeeIdAsync(
        int accountId,
        CancellationToken cancellationToken)
    {
        var employeeId = await _context.TaiKhoans
            .Where(account => account.MaTaiKhoan == accountId)
            .Select(account => account.MaNhanVien)
            .SingleOrDefaultAsync(cancellationToken);

        if (!employeeId.HasValue)
        {
            throw new InvalidOperationException(
                "Tài khoản chưa được liên kết với hồ sơ nhân viên.");
        }

        return employeeId.Value;
    }
}
