using MediaApp.Application.Features.Media.DTOs;
using MediatR;

namespace MediaApp.Application.Features.Media.Queries.GetApprovedMedias;

public record GetApprovedMediasQuery() : IRequest<List<MediaDto>>;