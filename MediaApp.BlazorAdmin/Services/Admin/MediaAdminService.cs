using Blazored.LocalStorage;
using MediaApp.BlazorAdmin.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MediaApp.BlazorAdmin.Services.Admin;

public class MediaAdminService : IMediaAdminService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public MediaAdminService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    private async Task AttachTokenAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("adminToken");
        if (!string.IsNullOrEmpty(token))
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<List<MediaItem>> GetAllAsync(string? status = null)
    {
        await AttachTokenAsync();

        var url = "api/media/admin/all";
        if (!string.IsNullOrEmpty(status))
            url += $"?status={status}";

        try
        {
            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return new List<MediaItem>();

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<MediaItem>>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                ?? new List<MediaItem>();
        }
        catch
        {
            return new List<MediaItem>();
        }
    }

    public async Task<bool> ApproveAsync(Guid id)
    {
        await AttachTokenAsync();

        try
        {
            var response = await _httpClient
                .PutAsync($"api/media/admin/{id}/approve", null);

            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> RejectAsync(Guid id, string reason)
    {
        await AttachTokenAsync();

        try
        {
            var response = await _httpClient.PutAsJsonAsync(
                $"api/media/admin/{id}/reject",
                new { reason });

            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}