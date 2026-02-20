using MediaApp.Application.Features.Media.DTOs;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Features.Media.Queries.GetMyMedias
{
    public record GetMyMediasQuery(string UserId) : IRequest<List<MediaDto>>;
}
