using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Restaurant.API.Authentication;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;

namespace Restaurant.API.Controllers;

// API quản lý công thức và định lượng nguyên liệu của món ăn.
[ApiController]
[Authorize(Roles = RestaurantRoles.ManagerOrEmployee)]
[Route("api/cong-thuc")]
public sealed class CongThucMonController : ControllerBase
{
    private readonly ICongThucMonService _service;

    public CongThucMonController(ICongThucMonService service)
    {
        _service = service;
    }

    [HttpGet("mon/{maMon:int}")]
    public async Task<ActionResult<IReadOnlyList<CongThucMonDto>>> GetByFood(
        int maMon,
        CancellationToken cancellationToken)
    {
        return Ok(await _service.GetByFoodAsync(maMon, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<CongThucMonDto>> Create(
        CreateCongThucMonRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var recipe = await _service.CreateAsync(request, cancellationToken);
            return Ok(recipe);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails { Title = exception.Message });
        }
        catch (KeyNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
        catch (InvalidOperationException exception)
        {
            return Conflict(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpPut("mon/{maMon:int}/nguyen-lieu/{maNguyenLieu:int}")]
    public async Task<ActionResult<CongThucMonDto>> Update(
        int maMon,
        int maNguyenLieu,
        UpdateCongThucMonRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var recipe = await _service.UpdateAsync(
                maMon,
                maNguyenLieu,
                request,
                cancellationToken);
            return recipe is null ? NotFound() : Ok(recipe);
        }
        catch (ArgumentException exception)
        {
            return BadRequest(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpDelete("mon/{maMon:int}/nguyen-lieu/{maNguyenLieu:int}")]
    public async Task<IActionResult> Delete(
        int maMon,
        int maNguyenLieu,
        CancellationToken cancellationToken)
    {
        return await _service.DeleteAsync(maMon, maNguyenLieu, cancellationToken)
            ? NoContent()
            : NotFound();
    }
}
