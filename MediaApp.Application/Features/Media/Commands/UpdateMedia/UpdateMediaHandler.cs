using MediaApp.Application.Common.Exceptions;
using MediaApp.Application.Common.Interfaces;
using MediaApp.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MediaApp.Application.Features.Media.Commands.UpdateMedia;

public class UpdateMediaHandler : IRequestHandler<UpdateMediaCommand>
{
    private readonly IAppDbContext _context;
    private readonly IFileStorageService _storage;

    public UpdateMediaHandler(IAppDbContext context, IFileStorageService storage)
    {
        _context = context;
        _storage = storage;
    }

    public async Task Handle(
        UpdateMediaCommand request,
        CancellationToken cancellationToken)
    {
        var media = await _context.Medias
            .FirstOrDefaultAsync(m => m.Id == request.MediaId, cancellationToken)
            ?? throw new NotFoundException("Media", request.MediaId);

        //  only the owner can update
        if (media.UserId != request.UserId)
            throw new ForbiddenException(
                "You can only update your own posts.");

        //  cannot update if already approved
        if (media.Status == MediaStatus.Approved)
            throw new ForbiddenException(
                "Approved posts cannot be updated.");

        // update text fields
        media.Title = request.Title;
        media.Description = request.Description;
        media.UpdatedAt = DateTime.UtcNow;

        //  if new file provided — delete old one and save new one
        if (request.File is not null)
        {
            // delete old file from disk
            _storage.Delete(media.FilePath);

            // save new file
            var newFilePath = await _storage.SaveAsync(
                request.File, cancellationToken);

            media.FilePath = newFilePath;
            media.MediaType = request.File.ContentType;
        }

        //  if post was rejected — reset to pending so admin reviews again
        if (media.Status == MediaStatus.Rejected)
        {
            media.Status = MediaStatus.Pending;
            media.RejectionReason = null;
        }

        await _context.SaveChangesAsync(cancellationToken);
    }
}