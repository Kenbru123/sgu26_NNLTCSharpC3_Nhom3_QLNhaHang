using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Restaurant.Application.DTOs;
using Restaurant.Web.Models;
using Restaurant.Web.Services;

namespace Restaurant.Web.Controllers;

/// <summary>Điều phối giỏ hàng, checkout và tra cứu đơn online qua API.</summary>
public sealed class CartController : Controller
{
    private readonly ICartApiService _cartApiService;
    private readonly IMonAnApiService _foodApiService;
    private readonly IOnlineOrderApiService _orderApiService;

    public CartController(
        ICartApiService cartApiService,
        IMonAnApiService foodApiService,
        IOnlineOrderApiService orderApiService)
    {
        _cartApiService = cartApiService;
        _foodApiService = foodApiService;
        _orderApiService = orderApiService;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> History(CancellationToken cancellationToken)
    {
        var orders = await _orderApiService.GetMyOrdersAsync(cancellationToken);
        return View("~/Views/Cart/LichSuDonHang.cshtml", orders);
    }

    [HttpGet]
    public IActionResult Lookup()
    {
        return View(
            "~/Views/Cart/TraCuuDonHang.cshtml",
            new GuestOrderLookupRequest { SDTNguoiNhan = string.Empty });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Lookup(
        GuestOrderLookupRequest model,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View("~/Views/Cart/TraCuuDonHang.cshtml", model);
        }

        var orders = await _orderApiService.LookupAsync(model, cancellationToken);
        if (orders is null)
        {
            ModelState.AddModelError(string.Empty, "Không tìm thấy đơn hàng phù hợp với mã đơn và số điện thoại.");
            return View("~/Views/Cart/TraCuuDonHang.cshtml", model);
        }

        return View("~/Views/Cart/KetQuaTraCuuDonHang.cshtml", orders);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var cartItems = await _cartApiService.GetItemsAsync(cancellationToken);
        var foods = await _foodApiService.GetAllAsync(
            cancellationToken: cancellationToken);
        var foodById = foods.ToDictionary(food => food.MaMon);

        // ViewModel tự tính thành tiền từng dòng và tổng giỏ từ giá hiện hành của món.
        return View("~/Views/Cart/GioHang.cshtml", new CartViewModel
        {
            Items = cartItems
                .Select(item => new CartLineViewModel(
                    item.MaMon,
                    item.SoLuong,
                    foodById.TryGetValue(item.MaMon, out var food) ? food : null))
                .ToList()
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Add(
        int foodId,
        int quantity = 1,
        CancellationToken cancellationToken = default)
    {
        if (quantity is < 1 or > 99)
        {
            TempData["CartError"] = "Số lượng phải từ 1 đến 99.";
            return RedirectToAction("Index", "Menu");
        }

        if (await _foodApiService.GetByIdAsync(foodId, cancellationToken) is null)
        {
            TempData["CartError"] = "Món ăn không tồn tại hoặc đã ngừng bán.";
            return RedirectToAction("Index", "Menu");
        }

        try
        {
            await _cartApiService.AddAsync(foodId, quantity, cancellationToken);
            TempData["CartMessage"] = "Đã thêm món vào giỏ hàng.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CartError"] = exception.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Update(
        int foodId,
        int quantity,
        CancellationToken cancellationToken)
    {
        if (quantity is < 1 or > 99)
        {
            TempData["CartError"] = "Số lượng phải từ 1 đến 99.";
            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _cartApiService.UpdateAsync(foodId, quantity, cancellationToken);
            TempData["CartMessage"] = "Đã cập nhật số lượng món.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CartError"] = exception.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Remove(
        int foodId,
        CancellationToken cancellationToken)
    {
        try
        {
            await _cartApiService.RemoveAsync(foodId, cancellationToken);
            TempData["CartMessage"] = "Đã xóa món khỏi giỏ hàng.";
        }
        catch (HttpRequestException exception)
        {
            TempData["CartError"] = exception.Message;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Checkout(CancellationToken cancellationToken)
    {
        if (!await HasAvailableItemsAsync(cancellationToken))
        {
            TempData["CartError"] =
                "Giỏ hàng đang trống hoặc có món đã ngừng bán.";
            return RedirectToAction(nameof(Index));
        }

        return View("~/Views/Cart/ThongTinDatHang.cshtml", new CheckoutViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public async Task<IActionResult> Checkout(
        CheckoutViewModel model,
        CancellationToken cancellationToken)
    {
        if (model.LoaiDon == "OnlineGiaoHang" &&
            string.IsNullOrWhiteSpace(model.DiaChiGiao))
        {
            ModelState.AddModelError(
                nameof(model.DiaChiGiao),
                "Vui lòng nhập địa chỉ giao hàng.");
        }

        if (model.LoaiDon == "OnlineNhanTaiQuay")
        {
            model.DiaChiGiao = null;
        }

        if (!await HasAvailableItemsAsync(cancellationToken))
        {
            ModelState.AddModelError(
                string.Empty,
                "Giỏ hàng đang trống hoặc có món đã ngừng bán.");
        }

        if (!ModelState.IsValid)
        {
            return View("~/Views/Cart/ThongTinDatHang.cshtml", model);
        }

        var request = new CreateOnlineOrderRequest
        {
            LoaiDon = model.LoaiDon,
            TenNguoiNhan = model.TenNguoiNhan.Trim(),
            SDTNguoiNhan = model.SDTNguoiNhan.Trim(),
            DiaChiGiao = model.LoaiDon == "OnlineGiaoHang"
                ? model.DiaChiGiao?.Trim()
                : null,
            GhiChu = string.IsNullOrWhiteSpace(model.GhiChu)
                ? null
                : model.GhiChu.Trim(),
            MonAn = (await _cartApiService.GetItemsAsync(cancellationToken))
                .Select(item => new OnlineOrderItemRequest(
                    item.MaMon,
                    item.SoLuong))
                .ToList()
        };

        try
        {
            var order = await _orderApiService.CreateAsync(
                request,
                cancellationToken);
            await _cartApiService.ClearAsync(cancellationToken);
            return View("~/Views/Cart/XacNhanDonHang.cshtml", order);
        }
        catch (HttpRequestException exception)
        {
            ModelState.AddModelError(string.Empty, exception.Message);
            return View("~/Views/Cart/ThongTinDatHang.cshtml", model);
        }
    }

    private async Task<bool> HasAvailableItemsAsync(
        CancellationToken cancellationToken)
    {
        var cartItems = await _cartApiService.GetItemsAsync(cancellationToken);
        if (cartItems.Count == 0)
        {
            return false;
        }

        var foods = await _foodApiService.GetAllAsync(
            cancellationToken: cancellationToken);
        var activeFoodIds = foods.Select(food => food.MaMon).ToHashSet();
        return cartItems.All(item => activeFoodIds.Contains(item.MaMon));
    }
}
