using AutoMapper;
using Safion.BL.DTOs.Sector;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class SectorProfile : Profile
    {
        public SectorProfile()
        {
            CreateMap<SectorCreateDto, Sector>();
            CreateMap<SectorUpdateDto, Sector>();
            CreateMap<Sector, SectorGetAllDto>();
        }
    }
}
