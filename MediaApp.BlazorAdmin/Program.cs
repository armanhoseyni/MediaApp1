using Blazored.LocalStorage;
using MediaApp.BlazorAdmin;
using MediaApp.BlazorAdmin.Services;
using MediaApp.BlazorAdmin.Services.Admin;
using MediaApp.BlazorAdmin.Services.User;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped<IMediaAdminService, MediaAdminService>();
builder.Services.AddScoped<IUserMediaService, UserMediaService>();
// HttpClient pointed at your API
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri("https://localhost:7014")  // your API URL
});

// Blazored LocalStorage — for storing JWT token
builder.Services.AddBlazoredLocalStorage();

// our services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMediaAdminService, MediaAdminService>();

await builder.Build().RunAsync();