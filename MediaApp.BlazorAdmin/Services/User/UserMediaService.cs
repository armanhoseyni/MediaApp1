using Blazored.LocalStorage;
using MediaApp.BlazorAdmin.Models;
using System.Net.Http.Headers;
using System.Text.Json;

namespace MediaApp.BlazorAdmin.Services.User;

public class UserMediaService : IUserMediaService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;

    public UserMediaService(HttpClient httpClient, ILocalStorageService localStorage)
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

    public async Task<List<MediaItem>> GetMyPostsAsync()
    {
        await AttachTokenAsync();

        try
        {
            var response = await _httpClient.GetAsync("api/media/my");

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

    public async Task<List<MediaItem>> GetFeedAsync()
    {
        await AttachTokenAsync();

        try
        {
            var response = await _httpClient.GetAsync("api/media/feed");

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

    public async Task<bool> UploadPostAsync(UploadPostModel model)
    {
        await AttachTokenAsync();

        try
        {
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(model.Title), "Title");
            content.Add(new StringContent(model.Description), "Description");

            var fileContent = new StreamContent(
                model.File.OpenReadStream(maxAllowedSize: 52_428_800));

            fileContent.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue(
                    model.File.ContentType);

            content.Add(fileContent, "File", model.File.Name);

            var response = await _httpClient
                .PostAsync("api/media/upload", content);

            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<bool> UpdatePostAsync(Guid id, UpdatePostModel model)
    {
        await AttachTokenAsync();

        try
        {
            using var content = new MultipartFormDataContent();

            content.Add(new StringContent(model.Title), "Title");
            content.Add(new StringContent(model.Description), "Description");

            if (model.File is not null)
            {
                var fileContent = new StreamContent(
                    model.File.OpenReadStream(maxAllowedSize: 52_428_800));

                fileContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue(
                        model.File.ContentType);

                content.Add(fileContent, "File", model.File.Name);
            }

            var response = await _httpClient
                .PutAsync($"api/media/{id}/update", content);

            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }
}