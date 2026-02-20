using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediaApp.Application.Common.Interfaces;
using MediaApp.Application.Features.Media.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Features.Media.Queries.GetAllMediasForAdmin
{
    public class GetAllMediasHandler : IRequestHandler<GetAllMediasQuery, List<MediaDto>>
    {
        private readonly IAppDbContext _context;
        private readonly IMapper _mapper;

        public GetAllMediasHandler(IAppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<List<MediaDto>> Handle(
            GetAllMediasQuery request,
            CancellationToken cancellationToken)
        {
            var query = _context.Medias
                .Include(m => m.User)
                .AsQueryable();

            // filter by status if provided
            if (request.Status.HasValue)
                query = query.Where(m => m.Status == request.Status.Value);

            return await query
                .OrderByDescending(m => m.CreatedAt)
                .ProjectTo<MediaDto>(_mapper.ConfigurationProvider)
                .ToListAsync(cancellationToken);
        }
    }
}
