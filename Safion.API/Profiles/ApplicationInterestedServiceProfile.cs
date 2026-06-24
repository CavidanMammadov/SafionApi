using AutoMapper;
using Safion.BL.DTOs.ApplicationInterestedService;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class ApplicationInterestedServiceProfile : Profile
    {
        public ApplicationInterestedServiceProfile()
        {
            CreateMap<ApplicationInterestedServiceCreateDto, ApplicationInterestedService>();
            CreateMap<ApplicationInterestedServiceUpdateDto, ApplicationInterestedService>();
            CreateMap<ApplicationInterestedService, ApplicationInterestedServiceGetAllDto>();
        }
    }
}
