using AutoMapper;
using Safion.BL.DTOs.Approach;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class ApproachProfile : Profile
    {
        public ApproachProfile()
        {
            CreateMap<ApproachCreateDto, Approach>();
            CreateMap<ApproachUpdateDto, Approach>();
            CreateMap<Approach, ApproachGetAllDto>();
        }
    }
}
