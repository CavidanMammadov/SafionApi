using AutoMapper;
using Safion.BL.DTOs.Package;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class PackageProfile : Profile
    {
        public PackageProfile()
        {
            CreateMap<PackageCreateDto, Package>();
            CreateMap<PackageUpdateDto, Package>();
            CreateMap<Package, PackageGetAllDto>();
        }
    }
}
