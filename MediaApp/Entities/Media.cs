using MediaApp.Domain.Common;
using MediaApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Domain.Entities
{
    public class Media: BaseEntity
    {
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        // path where the file is saved on disk e.g. /uploads/abc.jpg
        public string FilePath { get; set; } = string.Empty;

        // "image/jpeg" or "video/mp4" etc
        public string MediaType { get; set; } = string.Empty;

        public MediaStatus Status { get; set; } = MediaStatus.Pending;

        // only filled when admin rejects, example: "violates guidelines"
        public string? RejectionReason { get; set; }

        // Foreign Key to ApplicationUser
        public string UserId { get; set; } = string.Empty;

        // Navigation property
        public ApplicationUser User { get; set; } = null!;
    }
}
