using AutoMapper;
using AutoMapper.QueryableExtensions;     
using MediaApp.Application.Common.Interfaces;
using MediaApp.Application.Features.Media.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;      

namespace MediaApp.Application.Features.Media.Queries.GetMyMedias;

public class GetMyMediasHandler : IRequestHandler<GetMyMediasQuery, List<MediaDto>>
{
    private readonly IAppDbContext _context;
    private readonly IMapper _mapper;

    public GetMyMediasHandler(IAppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<MediaDto>> Handle(
        GetMyMediasQuery request,
        CancellationToken cancellationToken)
    {
        return await _context.Medias
            .Include(m => m.User)
            .Where(m => m.UserId == request.UserId)
            .OrderByDescending(m => m.CreatedAt)
            .ProjectTo<MediaDto>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
    }
}