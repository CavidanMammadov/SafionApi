using AutoMapper;
using Safion.BL.DTOs.Application;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class ApplicationProfile : Profile
    {
        public ApplicationProfile()
        {
            CreateMap<ApplicationCreateDto, Application>();
            CreateMap<ApplicationUpdateDto, Application>();
            CreateMap<Application, ApplicationGetAllDto>();
        }
    }
}
