using Restaurant.Application.DTOs;

namespace Restaurant.Web.Services;

public interface ICartApiService
{
    Task<IReadOnlyList<CartItemDto>> GetItemsAsync(CancellationToken cancellationToken);

    Task AddAsync(int foodId, int quantity, CancellationToken cancellationToken);

    Task UpdateAsync(int foodId, int quantity, CancellationToken cancellationToken);

    Task RemoveAsync(int foodId, CancellationToken cancellationToken);

    Task ClearAsync(CancellationToken cancellationToken);
}
