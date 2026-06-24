using AutoMapper;
using Safion.BL.DTOs.SocialMedia;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class SocialMediaProfile : Profile
    {
        public SocialMediaProfile()
        {
            CreateMap<SocialMediaCreateDto, SocialMedia>();
            CreateMap<SocialMediaUpdateDto, SocialMedia>();
            CreateMap<SocialMedia, SocialMediaGetAllDto>();
        }
    }
}
