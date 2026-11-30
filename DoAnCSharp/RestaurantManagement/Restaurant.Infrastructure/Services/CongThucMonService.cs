using Microsoft.EntityFrameworkCore;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Services;

// Quản lý định lượng nguyên liệu dùng để chế biến từng món ăn.
public sealed class CongThucMonService : ICongThucMonService
{
    private readonly RestaurantDbContext _context;

    public CongThucMonService(RestaurantDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CongThucMonDto>> GetByFoodAsync(
        int maMon,
        CancellationToken cancellationToken) => (await QueryAsync(cancellationToken))
            .Where(item => item.MaMon == maMon)
            .OrderBy(item => item.TenNguyenLieu)
            .ToList();

    public async Task<CongThucMonDto> CreateAsync(
        CreateCongThucMonRequest request,
        CancellationToken cancellationToken)
    {
        if (request.MaMon <= 0 || request.MaNguyenLieu <= 0 || request.DinhLuong <= 0)
        {
            throw new ArgumentException("Định lượng phải lớn hơn 0.");
        }

        var foodExists = await _context.MonAns
            .AnyAsync(item => item.MaMon == request.MaMon, cancellationToken);
        if (!foodExists)
        {
            throw new KeyNotFoundException("Không tìm thấy món ăn.");
        }

        var ingredientExists = await _context.NguyenLieus
            .AnyAsync(item => item.MaNguyenLieu == request.MaNguyenLieu,
                cancellationToken);
        if (!ingredientExists)
        {
            throw new KeyNotFoundException("Không tìm thấy nguyên liệu.");
        }

        var duplicate = await _context.CongThucMons.AnyAsync(
            item => item.MaMon == request.MaMon &&
                    item.MaNguyenLieu == request.MaNguyenLieu,
            cancellationToken);
        if (duplicate)
        {
            throw new InvalidOperationException(
                "Nguyên liệu này đã có trong công thức món.");
        }

        var recipe = new CongThucMon
        {
            MaMon = request.MaMon,
            MaNguyenLieu = request.MaNguyenLieu,
            DinhLuong = request.DinhLuong
        };
        _context.CongThucMons.Add(recipe);
        await _context.SaveChangesAsync(cancellationToken);

        return (await QueryAsync(cancellationToken))
            .Single(item => item.MaMon == recipe.MaMon &&
                            item.MaNguyenLieu == recipe.MaNguyenLieu);
    }

    public async Task<CongThucMonDto?> UpdateAsync(
        int maMon,
        int maNguyenLieu,
        UpdateCongThucMonRequest request,
        CancellationToken cancellationToken)
    {
        if (maMon <= 0 || maNguyenLieu <= 0 || request.DinhLuong <= 0)
        {
            throw new ArgumentException("Định lượng phải lớn hơn 0.");
        }

        var recipe = await _context.CongThucMons.SingleOrDefaultAsync(
            item => item.MaMon == maMon && item.MaNguyenLieu == maNguyenLieu,
            cancellationToken);
        if (recipe is null)
        {
            return null;
        }

        recipe.DinhLuong = request.DinhLuong;
        await _context.SaveChangesAsync(cancellationToken);
        return (await QueryAsync(cancellationToken)).Single(
            item => item.MaMon == maMon && item.MaNguyenLieu == maNguyenLieu);
    }

    public async Task<bool> DeleteAsync(
        int maMon,
        int maNguyenLieu,
        CancellationToken cancellationToken)
    {
        var recipe = await _context.CongThucMons.SingleOrDefaultAsync(
            item => item.MaMon == maMon && item.MaNguyenLieu == maNguyenLieu,
            cancellationToken);
        if (recipe is null)
        {
            return false;
        }

        _context.CongThucMons.Remove(recipe);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<List<CongThucMonDto>> QueryAsync(
        CancellationToken cancellationToken)
    {
        var rows = await (
            from recipe in _context.CongThucMons.AsNoTracking()
            join food in _context.MonAns.AsNoTracking()
                on recipe.MaMon equals food.MaMon
            join ingredient in _context.NguyenLieus.AsNoTracking()
                on recipe.MaNguyenLieu equals ingredient.MaNguyenLieu
            select new
            {
                recipe.MaMon,
                food.TenMon,
                recipe.MaNguyenLieu,
                ingredient.TenNguyenLieu,
                ingredient.DonViTinh,
                recipe.DinhLuong
            }).ToListAsync(cancellationToken);

        return rows.Select(row => new CongThucMonDto(
            row.MaMon,
            row.TenMon,
            row.MaNguyenLieu,
            row.TenNguyenLieu,
            row.DonViTinh,
            row.DinhLuong)).ToList();
    }
}
