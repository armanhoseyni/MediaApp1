using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using MediaApp.Domain.Entities;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Common.Interfaces
{
  
        public interface IAppDbContext
        {
            DbSet<Media> Medias { get; }
            Task<int> SaveChangesAsync(CancellationToken cancellationToken);
        }
    
}
