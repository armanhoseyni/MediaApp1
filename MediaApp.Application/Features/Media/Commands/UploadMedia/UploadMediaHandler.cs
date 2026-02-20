using MediaApp.Application.Common.Interfaces;
using MediaApp.Domain.Enums;
using MediatR;

// ✅ alias: tell C# exactly which "Media" you mean
using MediaEntity = MediaApp.Domain.Entities.Media;

namespace MediaApp.Application.Features.Media.Commands.UploadMedia;

public class UploadMediaHandler : IRequestHandler<UploadMediaCommand, Guid>
{
    private readonly IAppDbContext _context;
    private readonly IFileStorageService _storage;

    public UploadMediaHandler(IAppDbContext context, IFileStorageService storage)
    {
        _context = context;
        _storage = storage;
    }

    public async Task<Guid> Handle(
        UploadMediaCommand request,
        CancellationToken cancellationToken)
    {
        var filePath = await _storage.SaveAsync(request.File, cancellationToken);

        // ✅ use the alias instead of just "Media"
        var media = new MediaEntity
        {
            Title = request.Title,
            Description = request.Description,
            FilePath = filePath,
            MediaType = request.File.ContentType,
            UserId = request.UserId,
            Status = MediaStatus.Pending
        };

        _context.Medias.Add(media);
        await _context.SaveChangesAsync(cancellationToken);

        return media.Id;
    }
}