using MediatR;
using Microsoft.AspNetCore.Http;

namespace MediaApp.Application.Features.Media.Commands.UpdateMedia;

public record UpdateMediaCommand(
    Guid MediaId,
    string? Title,
    string? Description,
    IFormFile? File,   // optional — user may only update title/description
    string UserId
) : IRequest;