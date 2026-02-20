using MediaApp.Application.Common.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace MediaApp.Infrastructure.Services;

public class FileStorageService : IFileStorageService
{
    private readonly string _uploadPath;

    // ✅ allowed signatures (magic bytes) for each file type
    private static readonly Dictionary<string, byte[]> FileSignatures = new()
    {
        { ".jpg",  [0xFF, 0xD8, 0xFF] },
        { ".jpeg", [0xFF, 0xD8, 0xFF] },
        { ".png",  [0x89, 0x50, 0x4E, 0x47] },
        { ".gif",  [0x47, 0x49, 0x46, 0x38] },
        { ".mp4",  [0x00, 0x00, 0x00, 0x18] },
    };

    public FileStorageService(IConfiguration configuration)
    {
        _uploadPath = configuration["FileStorage:UploadPath"]
            ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

        if (!Directory.Exists(_uploadPath))
            Directory.CreateDirectory(_uploadPath);
    }

    public async Task<string> SaveAsync(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        // ✅ Step 1: validate magic bytes (real file type check)
        await ValidateFileSignatureAsync(file);

        // ✅ Step 2: generate safe unique filename — never trust original filename
        var extension = Path.GetExtension(file.FileName).ToLower();
        var safeFileName = $"{Guid.NewGuid()}{extension}";
        var fullPath = Path.Combine(_uploadPath, safeFileName);

        // ✅ Step 3: save file to disk
        await using var stream = new FileStream(
            fullPath, FileMode.Create, FileAccess.Write);
        await file.CopyToAsync(stream, cancellationToken);

        //  Step 4: return only the relative path for DB storage
        return Path.Combine("uploads", safeFileName).Replace("\\", "/");
    }

    public void Delete(string filePath)
    {
        var fullPath = Path.Combine(
            Directory.GetCurrentDirectory(), "wwwroot", filePath);

        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    // reads first bytes of file and compares to known signatures
    private static async Task ValidateFileSignatureAsync(IFormFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLower();

        if (!FileSignatures.TryGetValue(extension, out var signature))
            throw new InvalidOperationException("File type not supported");

        using var reader = new BinaryReader(file.OpenReadStream());
        var headerBytes = reader.ReadBytes(signature.Length);

        if (!headerBytes.SequenceEqual(signature))
            throw new InvalidOperationException(
                "File content does not match its extension. Upload rejected.");
    }
}