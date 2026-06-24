using AutoMapper;
using Safion.BL.DTOs.Landing;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class LandingProfile : Profile
    {
        public LandingProfile()
        {
            CreateMap<LandingCreateDto, Landing>();
            CreateMap<LandingUpdateDto, Landing>();
            CreateMap<Landing, LandingGetAllDto>();
        }
    }
}
