using Microsoft.AspNetCore.Components.Forms;

namespace MediaApp.BlazorAdmin.Models
{
    public class UploadPostModel
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IBrowserFile File { get; set; } = null!;
    }
}
