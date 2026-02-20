using MediaApp.BlazorAdmin.Models;

namespace MediaApp.BlazorAdmin.Services;

public interface IAuthService
{
    Task<bool> LoginAsync(LoginModel model);
    Task LogoutAsync();
    Task<string?> GetTokenAsync();
    Task<bool> IsAuthenticatedAsync();

    Task<bool> IsAdminAsync();     
    Task<string> GetRoleAsync();
}