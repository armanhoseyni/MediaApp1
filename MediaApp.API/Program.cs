using MediaApp.API.Extensions;
using MediaApp.API.Middleware;
using MediaApp.Infrastructure;
using MediaApp.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using Serilog.Enrichers;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// =============================================
// 1. SERILOG — configure before anything else
// =============================================
builder.Host.UseSerilog((context, config) =>
    config
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .WriteTo.Console()
        .WriteTo.File(
            path: "Logs/mediaapp-.log",
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 7));

// =============================================
// 2. CONTROLLERS + API EXPLORER
// =============================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// =============================================
// 3. SWAGGER WITH JWT
// =============================================
builder.Services.AddSwaggerWithJwt();

// =============================================
// 4. APPLICATION SERVICES (MediatR, AutoMapper, FluentValidation)
// =============================================
builder.Services.AddApplicationServices();

// =============================================
// 5. INFRASTRUCTURE (EF, Identity, JWT, Services)
// =============================================
builder.Services.AddInfrastructure(builder.Configuration);

// =============================================
// 6. CORS — allow Blazor WASM to call the API
// =============================================
builder.Services.AddCors(options =>
    options.AddPolicy("BlazorPolicy", policy =>
        policy
            .WithOrigins(
                "https://localhost:7280",   // Blazor dev URL
                "http://localhost:5200")
            .AllowAnyHeader()
            .AllowAnyMethod()));

// =============================================
// 7. RATE LIMITING — prevent abuse on upload
// =============================================
builder.Services.AddRateLimiter(options =>
{
    // upload: max 10 requests per minute per user
    options.AddFixedWindowLimiter("upload", config =>
    {
        config.PermitLimit = 10;
        config.Window = TimeSpan.FromMinutes(1);
        config.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        config.QueueLimit = 2;
    });

    // login: max 5 attempts per minute (brute force protection)
    options.AddFixedWindowLimiter("auth", config =>
    {
        config.PermitLimit = 5;
        config.Window = TimeSpan.FromMinutes(1);
        config.QueueLimit = 0;
    });

    // return 429 Too Many Requests on limit hit
    options.OnRejected = async (context, token) =>
    {
        context.HttpContext.Response.StatusCode = 429;
        await context.HttpContext.Response.WriteAsJsonAsync(new
        {
            status = 429,
            message = "Too many requests. Please slow down.",
            retryAfter = "60 seconds"
        }, token);
    };
});

// =============================================
// 8. STATIC FILES (for serving uploaded media)
// =============================================
builder.Services.AddDirectoryBrowser();

var app = builder.Build();

// =============================================
// MIDDLEWARE PIPELINE — ORDER IS CRITICAL ⚠️
// =============================================

// 1. global exception handler — must be FIRST to catch everything
app.UseMiddleware<ExceptionHandlingMiddleware>();

// 2. request/response logging
app.UseMiddleware<RequestLoggingMiddleware>();

// 3. Serilog HTTP request logging
app.UseSerilogRequestLogging();

// 4. CORS — before auth
app.UseCors("BlazorPolicy");


// 5. swagger — only in development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MediaApp API v1");
        options.DisplayRequestDuration();   // shows how long each request takes
    });
}

//6. HTTPS redirect
app.UseHttpsRedirection();

// 7. serve static files (uploaded images/videos)
app.UseStaticFiles();


// 8. rate limiting
app.UseRateLimiter();

// 9. authentication — WHO are you?
app.UseAuthentication();

// 10. authorization — WHAT can you do?
app.UseAuthorization();

// 11. map controllers
app.MapControllers();

// =============================================
// SEED DATABASE ON STARTUP
// =============================================
using (var scope = app.Services.CreateScope())
{
    try
    {
        await RoleSeeder.SeedAsync(scope.ServiceProvider);
        await RoleSeeder.SeedAdminUserAsync(scope.ServiceProvider);

        Log.Information("Database seeded successfully");
    }
    catch (Exception ex)
    {
        Log.Fatal(ex, "Failed to seed database on startup");
        throw;
    }
}

app.Run();
