using AutoMapper;
using Safion.BL.DTOs.Essence;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class EssenceProfile : Profile
    {
        public EssenceProfile()
        {
            CreateMap<EssenceCreateDto, Essence>();
            CreateMap<EssenceUpdateDto, Essence>();
            CreateMap<Essence, EssenceGetAllDto>();
        }
    }
}
