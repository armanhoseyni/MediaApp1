using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediaApp.Application.Common.Interfaces;
using MediaApp.Application.Features.Media.DTOs;
using MediaApp.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace MediaApp.Application.Features.Media.Queries.GetApprovedMedias;

public class GetApprovedMediasHandler
    : IRequestHandler<GetApprovedMediasQuery, List<MediaDto>>
{
    private readonly IAppDbContext _context;
    private readonly IMapper _mapper;

    public GetApprovedMediasHandler(IAppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<MediaDto>> Handle(
        GetApprovedMediasQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.Medias
            .Include(m => m.User)
            .Where(m => m.Status == MediaStatus.Approved)
            .OrderByDescending(m => m.CreatedAt)
            .ProjectTo<MediaDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}