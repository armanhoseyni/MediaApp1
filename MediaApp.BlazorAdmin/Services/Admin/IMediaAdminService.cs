using MediaApp.BlazorAdmin.Models;

namespace MediaApp.BlazorAdmin.Services.Admin;

public interface IMediaAdminService
{
    Task<List<MediaItem>> GetAllAsync(string? status = null);
    Task<bool> ApproveAsync(Guid id);
    Task<bool> RejectAsync(Guid id, string reason);
}