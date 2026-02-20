using AutoMapper;
using MediaApp.Application.Features.Media.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MediaApp.Domain.Entities;

namespace MediaApp.Application.Common.Mappings
{
    internal class MediaProfile : Profile
    {
        public MediaProfile()
        {
            // Map Media entity → MediaDto
            CreateMap<Media, MediaDto>()
                .ForMember(dest => dest.UserFullName,
                    opt => opt.MapFrom(src => src.User.FullName))
                .ForMember(dest => dest.Status,
                    opt => opt.MapFrom(src => src.Status.ToString()));
        }
    }
}
