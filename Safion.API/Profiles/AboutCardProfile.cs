using AutoMapper;
using Safion.BL.DTOs.AboutCard;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class AboutCardProfile : Profile
    {
        public AboutCardProfile()
        {
            CreateMap<AboutCardCreateDto, AboutCard>();
            CreateMap<AboutCardUpdateDto, AboutCard>();
            CreateMap<AboutCard, AboutCardGetAllDto>();
        }
    }
}
