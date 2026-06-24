using AutoMapper;
using Safion.BL.DTOs.Advantage;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class AdvantageProfile : Profile
    {
        public AdvantageProfile()
        {
            CreateMap<AdvantageCreateDto, Advantage>();
            CreateMap<AdvantageUpdateDto, Advantage>();
            CreateMap<Advantage, AdvantageGetAllDto>();
        }
    }
}
