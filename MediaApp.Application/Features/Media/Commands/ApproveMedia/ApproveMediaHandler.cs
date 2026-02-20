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

namespace MediaApp.Application.Features.Media.Commands.ApproveMedia
{
    public class ApproveMediaHandler : IRequestHandler<ApproveMediaCommand>
    {
        private readonly IAppDbContext _context;

        public ApproveMediaHandler(IAppDbContext context) => _context = context;

        public async Task Handle(
            ApproveMediaCommand request,
            CancellationToken cancellationToken)
        {
            var media = await _context.Medias
                .FirstOrDefaultAsync(m => m.Id == request.MediaId, cancellationToken)
                ?? throw new NotFoundException("Media", request.MediaId);

            media.Status = MediaStatus.Approved;
            media.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
