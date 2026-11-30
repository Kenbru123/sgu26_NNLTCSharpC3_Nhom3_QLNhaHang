using Restaurant.Application.DTOs;

namespace Restaurant.Application.Interfaces;

public interface ICartService
{
    Task<IReadOnlyList<CartItemDto>> GetItemsAsync(
        int customerId,
        CancellationToken cancellationToken);

    Task AddAsync(
        int customerId,
        int foodId,
        int quantity,
        CancellationToken cancellationToken);

    Task SetQuantityAsync(
        int customerId,
        int foodId,
        int quantity,
        CancellationToken cancellationToken);

    Task RemoveAsync(
        int customerId,
        int foodId,
        CancellationToken cancellationToken);

    Task ClearAsync(
        int customerId,
        CancellationToken cancellationToken);
}
