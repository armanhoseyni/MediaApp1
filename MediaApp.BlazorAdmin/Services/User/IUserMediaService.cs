using MediaApp.BlazorAdmin.Models;

namespace MediaApp.BlazorAdmin.Services.User
{
    public interface IUserMediaService
    {
        Task<List<MediaItem>> GetMyPostsAsync();
        Task<List<MediaItem>> GetFeedAsync();
        Task<bool> UploadPostAsync(UploadPostModel model);
        Task<bool> UpdatePostAsync(Guid id, UpdatePostModel model);
    }
}
