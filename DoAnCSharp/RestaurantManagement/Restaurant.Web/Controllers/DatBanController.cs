using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.DTOs;
using Restaurant.Web.Models;
using Restaurant.Web.Services;

namespace Restaurant.Web.Controllers;

// Trang khách hàng gửi yêu cầu đặt bàn và xem lịch sử do API cung cấp.
[Authorize]
public sealed class DatBanController : Controller
{
    private readonly IDatBanApiService _datBanApiService;

    public DatBanController(IDatBanApiService datBanApiService)
    {
        _datBanApiService = datBanApiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var history = await _datBanApiService.GetMyReservationsAsync(cancellationToken);
        if (TempData.TryGetValue("DatBanSuccess", out var successMessage))
        {
            ViewData["SuccessMessage"] = successMessage;
        }

        var model = new DatBanViewModel { LichSu = history };
        model.BanTrong = await GetAvailableTablesAsync(
            model.ThoiGianDen,
            model.SoLuongKhach,
            cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(
        DatBanViewModel model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.LichSu = await GetHistoryAsync(cancellationToken);
            model.BanTrong = await GetAvailableTablesAsync(
                model.ThoiGianDen,
                model.SoLuongKhach,
                cancellationToken);
            return View(model);
        }

        try
        {
            await _datBanApiService.CreateAsync(
                new CreateDatBanRequest
                {
                    ThoiGianDen = model.ThoiGianDen,
                    SoLuongKhach = model.SoLuongKhach,
                    MaBan = model.MaBan,
                    GhiChu = model.GhiChu
                },
                cancellationToken);

            TempData["DatBanSuccess"] =
                "Đặt bàn thành công. Nhà hàng sẽ xác nhận yêu cầu của bạn sớm nhất.";
            return RedirectToAction(nameof(Index));
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            model.LichSu = await GetHistoryAsync(cancellationToken);
            model.BanTrong = await GetAvailableTablesAsync(
                model.ThoiGianDen,
                model.SoLuongKhach,
                cancellationToken);
            return View(model);
        }
    }

    private async Task<IReadOnlyList<DatBanResponse>> GetHistoryAsync(
        CancellationToken cancellationToken)
    {
        return await _datBanApiService.GetMyReservationsAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<DatBanTableOption>> GetAvailableTablesAsync(
        DateTime thoiGianDen,
        int soLuongKhach,
        CancellationToken cancellationToken)
    {
        try
        {
            return await _datBanApiService.GetAvailableTablesAsync(
                thoiGianDen,
                soLuongKhach,
                cancellationToken);
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }
}
