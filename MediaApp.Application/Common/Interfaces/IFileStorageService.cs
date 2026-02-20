using Microsoft.AspNetCore.Http;

namespace MediaApp.Application.Common.Interfaces;

public interface IFileStorageService
{
    Task<string> SaveAsync(IFormFile file, CancellationToken cancellationToken);
    void Delete(string filePath);
}