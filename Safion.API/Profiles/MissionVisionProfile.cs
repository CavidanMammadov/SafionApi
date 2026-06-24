using AutoMapper;
using Safion.BL.DTOs.MissionVision;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class MissionVisionProfile : Profile
    {
        public MissionVisionProfile()
        {
            CreateMap<MissionVisionCreateDto, MissionVision>();
            CreateMap<MissionVisionUpdateDto, MissionVision>();
            CreateMap<MissionVision, MissionVisionGetAllDto>();
        }
    }
}
