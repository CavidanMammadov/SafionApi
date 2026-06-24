using AutoMapper;
using Safion.BL.DTOs.Resource;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class ResourceProfile : Profile
    {
        public ResourceProfile()
        {
            CreateMap<ResourceCreateDto, Resource>();
            CreateMap<ResourceUpdateDto, Resource>();
            CreateMap<Resource, ResourceGetAllDto>();
        }
    }
}
