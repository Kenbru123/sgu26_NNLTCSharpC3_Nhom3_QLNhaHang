using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;

namespace Restaurant.API.Controllers;

[ApiController]
[Authorize(Roles = "KhachHang")]
[Route("api/gio-hang")]
public sealed class GioHangController : ControllerBase
{
    private readonly ICartService _cartService;

    public GioHangController(ICartService cartService)
    {
        _cartService = cartService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CartItemDto>>> Get(
        CancellationToken cancellationToken)
    {
        return Ok(await _cartService.GetItemsAsync(
            GetCustomerId(),
            cancellationToken));
    }

    [HttpPost("{foodId:int}")]
    public async Task<IActionResult> Add(
        int foodId,
        [FromQuery] int quantity = 1,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _cartService.AddAsync(
                GetCustomerId(),
                foodId,
                quantity,
                cancellationToken);
            return NoContent();
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails { Title = exception.Message });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpPut("{foodId:int}")]
    public async Task<IActionResult> Update(
        int foodId,
        UpdateCartItemRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _cartService.SetQuantityAsync(
                GetCustomerId(),
                foodId,
                request.SoLuong,
                cancellationToken);
            return NoContent();
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails { Title = exception.Message });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpDelete("{foodId:int}")]
    public async Task<IActionResult> Remove(
        int foodId,
        CancellationToken cancellationToken)
    {
        await _cartService.RemoveAsync(
            GetCustomerId(),
            foodId,
            cancellationToken);
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> Clear(CancellationToken cancellationToken)
    {
        await _cartService.ClearAsync(
            GetCustomerId(),
            cancellationToken);
        return NoContent();
    }

    private int GetCustomerId()
    {
        if (!int.TryParse(User.FindFirst("customerId")?.Value, out var customerId) ||
            customerId <= 0)
        {
            throw new InvalidOperationException("Tài khoản chưa được liên kết với khách hàng.");
        }

        return customerId;
    }
}
