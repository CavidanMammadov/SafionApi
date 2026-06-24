using AutoMapper;
using Safion.BL.DTOs.WhySafion;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class WhySafionProfile : Profile
    {
        public WhySafionProfile()
        {
            CreateMap<WhySafionCreateDto, WhySafion>();
            CreateMap<WhySafionUpdateDto, WhySafion>();
            CreateMap<WhySafion, WhySafionGetAllDto>();
        }
    }
}
