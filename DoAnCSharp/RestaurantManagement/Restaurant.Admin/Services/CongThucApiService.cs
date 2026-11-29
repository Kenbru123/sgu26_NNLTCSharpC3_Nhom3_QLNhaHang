using System.Net.Http.Json;
using System.Text.Json;
using Restaurant.Application.DTOs;

namespace Restaurant.Admin.Services;

// Client gọi API quản lý công thức món.
public sealed class CongThucApiService
{
    private readonly HttpClient _httpClient;

    public CongThucApiService()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7053/")
        };
        ApiSession.ApplyAuthorization(_httpClient);
    }

    public Task<List<CongThucMonDto>> GetByFoodAsync(int maMon) =>
        GetAsync<List<CongThucMonDto>>($"api/cong-thuc/mon/{maMon}");

    public Task<CongThucMonDto> CreateAsync(CreateCongThucMonRequest request) =>
        SendAsync<CongThucMonDto>(HttpMethod.Post, "api/cong-thuc", request);

    public Task<CongThucMonDto> UpdateAsync(
        int maMon,
        int maNguyenLieu,
        UpdateCongThucMonRequest request) =>
        SendAsync<CongThucMonDto>(
            HttpMethod.Put,
            $"api/cong-thuc/mon/{maMon}/nguyen-lieu/{maNguyenLieu}",
            request);

    public Task DeleteAsync(int maMon, int maNguyenLieu) =>
        SendWithoutResponseAsync(
            HttpMethod.Delete,
            $"api/cong-thuc/mon/{maMon}/nguyen-lieu/{maNguyenLieu}");

    private async Task<T> GetAsync<T>(string path)
        where T : class
    {
        using var response = await _httpClient.GetAsync(path);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new InvalidOperationException("API không trả về dữ liệu như mong đợi.");
    }

    private async Task<T> SendAsync<T>(HttpMethod method, string path, object request)
        where T : class
    {
        using var message = new HttpRequestMessage(method, path)
        {
            Content = JsonContent.Create(request)
        };
        using var response = await _httpClient.SendAsync(message);
        await EnsureSuccessAsync(response);
        return await response.Content.ReadFromJsonAsync<T>()
            ?? throw new InvalidOperationException("API không trả về dữ liệu như mong đợi.");
    }

    private async Task SendWithoutResponseAsync(HttpMethod method, string path)
    {
        using var message = new HttpRequestMessage(method, path);
        using var response = await _httpClient.SendAsync(message);
        await EnsureSuccessAsync(response);
    }

    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = response.ReasonPhrase ?? "Lỗi gọi API.";
        var body = await response.Content.ReadAsStringAsync();
        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                using var document = JsonDocument.Parse(body);
                var root = document.RootElement;
                if (root.TryGetProperty("title", out var title) &&
                    title.ValueKind == JsonValueKind.String)
                {
                    message = title.GetString() ?? message;
                }
            }
            catch (JsonException)
            {
                message = body;
            }
        }

        throw new HttpRequestException(message, null, response.StatusCode);
    }
}
