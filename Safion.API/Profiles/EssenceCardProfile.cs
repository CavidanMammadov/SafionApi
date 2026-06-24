using AutoMapper;
using Safion.BL.DTOs.EssenceCard;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class EssenceCardProfile : Profile
    {
        public EssenceCardProfile()
        {
            CreateMap<EssenceCardCreateDto, EssenceCard>();
            CreateMap<EssenceCardUpdateDto, EssenceCard>();
            CreateMap<EssenceCard, EssenceCardGetAllDto>();
        }
    }
}
