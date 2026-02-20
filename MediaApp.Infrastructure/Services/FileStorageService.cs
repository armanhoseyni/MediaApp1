using MediaApp.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Infrastructure.Services
{
    public class FileStorageService : IFileStorageService
   {
        private readonly string _uploadPath;
       
        public FileStorageService(IConfiguration configuration)
        {
            // reads from appsettings.json → "FileStorage:UploadPath"
            // falls back to wwwroot/uploads if not configured
            _uploadPath = configuration["FileStorage:UploadPath"]
                ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

            // create folder if it doesn't exist
            if (!Directory.Exists(_uploadPath))
                Directory.CreateDirectory(_uploadPath);
        }

        public async Task<string> SaveAsync(
            IFormFile file,
            CancellationToken cancellationToken)
        {
            // generate unique filename to avoid collisions
            var extension = Path.GetExtension(file.FileName);
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(_uploadPath, uniqueFileName);

            await using var stream = new FileStream(fullPath, FileMode.Create);
            await file.CopyToAsync(stream, cancellationToken);

            // return relative path to store in DB
            return Path.Combine("uploads", uniqueFileName);
        }

        public void Delete(string filePath)
        {
            var fullPath = Path.Combine(
                Directory.GetCurrentDirectory(), "wwwroot", filePath);

            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }
    }
}
