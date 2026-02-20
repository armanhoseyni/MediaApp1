using MediaApp.Application.Features.Media.DTOs;
using MediaApp.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Features.Media.Queries.GetAllMediasForAdmin
{
    public record GetAllMediasQuery(MediaStatus? Status = null) : IRequest<List<MediaDto>>;
}
