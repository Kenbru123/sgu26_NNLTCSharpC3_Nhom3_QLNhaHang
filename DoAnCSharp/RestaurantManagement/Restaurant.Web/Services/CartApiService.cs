using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Restaurant.Application.DTOs;

namespace Restaurant.Web.Services;

public sealed class CartApiService : ICartApiService
{
    private readonly HttpClient _httpClient;

    public CartApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IReadOnlyList<CartItemDto>> GetItemsAsync(
        CancellationToken cancellationToken)
    {
        using var response = await _httpClient.GetAsync(
            "api/gio-hang",
            cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<List<CartItemDto>>(
                   cancellationToken: cancellationToken)
               ?? [];
    }

    public Task AddAsync(
        int foodId,
        int quantity,
        CancellationToken cancellationToken) =>
        SendAsync(HttpMethod.Post, $"api/gio-hang/{foodId}?quantity={quantity}", null, cancellationToken);

    public Task UpdateAsync(
        int foodId,
        int quantity,
        CancellationToken cancellationToken) =>
        SendAsync(HttpMethod.Put, $"api/gio-hang/{foodId}", new UpdateCartItemRequest(quantity), cancellationToken);

    public Task RemoveAsync(
        int foodId,
        CancellationToken cancellationToken) =>
        SendAsync(HttpMethod.Delete, $"api/gio-hang/{foodId}", null, cancellationToken);

    public Task ClearAsync(CancellationToken cancellationToken) =>
        SendAsync(HttpMethod.Delete, "api/gio-hang", null, cancellationToken);

    private async Task SendAsync(
        HttpMethod method,
        string path,
        object? body,
        CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(method, path);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body);
        }

        using var response = await _httpClient.SendAsync(request, cancellationToken);
        await EnsureSuccessAsync(response, cancellationToken);
    }

    private static async Task EnsureSuccessAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var body = await response.Content.ReadAsStringAsync(cancellationToken);
        var message = response.ReasonPhrase ?? "Không thể cập nhật giỏ hàng.";
        try
        {
            using var document = JsonDocument.Parse(body);
            if (document.RootElement.TryGetProperty("title", out var title) &&
                title.ValueKind == JsonValueKind.String)
            {
                message = title.GetString() ?? message;
            }
        }
        catch (JsonException)
        {
            if (!string.IsNullOrWhiteSpace(body))
            {
                message = body;
            }
        }

        throw new HttpRequestException(message, null, response.StatusCode);
    }
}
