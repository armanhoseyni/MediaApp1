using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Domain.Entities
{
    public class ApplicationUser: IdentityUser
    {

        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property - one user has many medias
        public ICollection<Media> Medias { get; set; } = new List<Media>();
    }
}
