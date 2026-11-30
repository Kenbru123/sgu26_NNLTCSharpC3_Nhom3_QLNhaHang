using System.Data;
using Microsoft.EntityFrameworkCore;
using Restaurant.Application.DTOs;
using Restaurant.Application.Interfaces;
using Restaurant.Domain.Entities;
using Restaurant.Infrastructure.Data;

namespace Restaurant.Infrastructure.Services;

public sealed class CartService : ICartService
{
    private readonly RestaurantDbContext _context;

    public CartService(RestaurantDbContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<CartItemDto>> GetItemsAsync(
        int customerId,
        CancellationToken cancellationToken)
    {
        return await (
                from cart in _context.GioHangs.AsNoTracking()
                join detail in _context.ChiTietGioHangs.AsNoTracking()
                    on cart.MaGioHang equals detail.MaGioHang
                where cart.MaKhachHang == customerId
                orderby detail.MaMon
                select new CartItemDto(detail.MaMon, detail.SoLuong))
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(
        int customerId,
        int foodId,
        int quantity,
        CancellationToken cancellationToken)
    {
        ValidateQuantity(quantity);
        await EnsureActiveFoodAsync(foodId, cancellationToken);

        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var cart = await GetOrCreateCartAsync(customerId, cancellationToken);
        var detail = await _context.ChiTietGioHangs
            .SingleOrDefaultAsync(
                item => item.MaGioHang == cart.MaGioHang && item.MaMon == foodId,
                cancellationToken);

        if (detail is null)
        {
            _context.ChiTietGioHangs.Add(new ChiTietGioHang
            {
                MaGioHang = cart.MaGioHang,
                MaMon = foodId,
                SoLuong = quantity
            });
        }
        else
        {
            // Công thức số lượng sau khi thêm: số lượng cũ + số lượng mới, giới hạn tối đa 99.
            detail.SoLuong = Math.Min(detail.SoLuong + quantity, 99);
        }

        cart.NgayCapNhat = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    public async Task SetQuantityAsync(
        int customerId,
        int foodId,
        int quantity,
        CancellationToken cancellationToken)
    {
        ValidateQuantity(quantity);
        await EnsureActiveFoodAsync(foodId, cancellationToken);

        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var cart = await _context.GioHangs
            .SingleOrDefaultAsync(item => item.MaKhachHang == customerId, cancellationToken);
        if (cart is null)
        {
            return;
        }

        var detail = await _context.ChiTietGioHangs
            .SingleOrDefaultAsync(
                item => item.MaGioHang == cart.MaGioHang && item.MaMon == foodId,
                cancellationToken);
        if (detail is not null)
        {
            detail.SoLuong = quantity;
            cart.NgayCapNhat = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task RemoveAsync(
        int customerId,
        int foodId,
        CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var cart = await _context.GioHangs
            .SingleOrDefaultAsync(item => item.MaKhachHang == customerId, cancellationToken);
        if (cart is null)
        {
            return;
        }

        var detail = await _context.ChiTietGioHangs
            .SingleOrDefaultAsync(
                item => item.MaGioHang == cart.MaGioHang && item.MaMon == foodId,
                cancellationToken);
        if (detail is not null)
        {
            _context.ChiTietGioHangs.Remove(detail);
            cart.NgayCapNhat = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
    }

    public async Task ClearAsync(
        int customerId,
        CancellationToken cancellationToken)
    {
        await using var transaction = await _context.Database
            .BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        var cart = await _context.GioHangs
            .SingleOrDefaultAsync(item => item.MaKhachHang == customerId, cancellationToken);
        if (cart is null)
        {
            return;
        }

        var details = await _context.ChiTietGioHangs
            .Where(item => item.MaGioHang == cart.MaGioHang)
            .ToListAsync(cancellationToken);
        _context.ChiTietGioHangs.RemoveRange(details);
        cart.NgayCapNhat = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private async Task<GioHang> GetOrCreateCartAsync(
        int customerId,
        CancellationToken cancellationToken)
    {
        var cart = await _context.GioHangs
            .SingleOrDefaultAsync(item => item.MaKhachHang == customerId, cancellationToken);
        if (cart is not null)
        {
            return cart;
        }

        cart = new GioHang
        {
            MaKhachHang = customerId,
            NgayCapNhat = DateTime.UtcNow
        };
        _context.GioHangs.Add(cart);
        await _context.SaveChangesAsync(cancellationToken);
        return cart;
    }

    private async Task EnsureActiveFoodAsync(
        int foodId,
        CancellationToken cancellationToken)
    {
        if (foodId <= 0 || !await _context.MonAns.AnyAsync(
                item => item.MaMon == foodId && item.TrangThai,
                cancellationToken))
        {
            throw new KeyNotFoundException("Món ăn không tồn tại hoặc đã ngừng bán.");
        }
    }

    private static void ValidateQuantity(int quantity)
    {
        if (quantity is < 1 or > 99)
        {
            throw new ArgumentException("Số lượng phải từ 1 đến 99.");
        }
    }
}
