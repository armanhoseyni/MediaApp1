using Blazored.LocalStorage;
using MediaApp.BlazorAdmin.Models;
using System.Net.Http.Json;
using System.Text.Json;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace MediaApp.BlazorAdmin.Services;

public class AuthService : IAuthService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;
    private const string TokenKey = "adminToken";

    public AuthService(HttpClient httpClient, ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<bool> LoginAsync(LoginModel model)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", new
            {
                email = model.Email,
                password = model.Password
            });

            if (!response.IsSuccessStatusCode)
                return false;

            var content = await response.Content.ReadAsStringAsync();

            var authResponse = JsonSerializer.Deserialize<AuthResponse>(content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (authResponse is null || string.IsNullOrEmpty(authResponse.Token))
                return false;

            // ✅ allow both Admin and User roles
            if (!authResponse.Roles.Contains("Admin") &&
                !authResponse.Roles.Contains("User"))
                return false;

            // save token and name
            await _localStorage.SetItemAsync(TokenKey, authResponse.Token);
            await _localStorage.SetItemAsync("adminName", authResponse.FullName);

            // ✅ save role so pages can check it
            await _localStorage.SetItemAsync("userRole",
                authResponse.Roles.Contains("Admin") ? "Admin" : "User");

            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", authResponse.Token);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public async Task LogoutAsync()
    {
        await _localStorage.RemoveItemAsync(TokenKey);
        await _localStorage.RemoveItemAsync("adminName");
        await _localStorage.RemoveItemAsync("userRole");  // ✅
        _httpClient.DefaultRequestHeaders.Authorization = null;
    }

    public async Task<string?> GetTokenAsync()
    {
        try
        {
            return await _localStorage.GetItemAsync<string>(TokenKey);
        }
        catch
        {
            return null;
        }
    }

    public async Task<bool> IsAuthenticatedAsync()
    {
        var token = await GetTokenAsync();
        return !string.IsNullOrEmpty(token);
    }

    public async Task<bool> IsAdminAsync()
    {
        var role = await _localStorage.GetItemAsync<string>("userRole");
        return role == "Admin";
    }

    public async Task<string> GetRoleAsync()
    {
        return await _localStorage
            .GetItemAsync<string>("userRole") ?? "User";
    }
}
