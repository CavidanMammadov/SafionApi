using AutoMapper;
using Safion.BL.DTOs.PackageOption;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class PackageOptionProfile : Profile
    {
        public PackageOptionProfile()
        {
            CreateMap<PackageOptionCreateDto, PackageOption>();
            CreateMap<PackageOptionUpdateDto, PackageOption>();
            CreateMap<PackageOption, PackageOptionGetAllDto>();
        }
    }
}
