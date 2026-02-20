using MediaApp.Application.Common.Exceptions;
using MediaApp.Application.Common.Interfaces;
using MediaApp.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Features.Media.Commands.RejectMedia
{
    public class RejectMediaHandler : IRequestHandler<RejectMediaCommand>
    {
        private readonly IAppDbContext _context;

        public RejectMediaHandler(IAppDbContext context) => _context = context;

        public async Task Handle(
            RejectMediaCommand request,
            CancellationToken cancellationToken)
        {
            var media = await _context.Medias
                .FirstOrDefaultAsync(m => m.Id == request.MediaId, cancellationToken)
                ?? throw new NotFoundException("Media", request.MediaId);

            media.Status = MediaStatus.Rejected;
            media.RejectionReason = request.Reason;
            media.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
