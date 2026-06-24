using AutoMapper;
using Safion.BL.DTOs.CompanyValue;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class CompanyValueProfile : Profile
    {
        public CompanyValueProfile()
        {
            CreateMap<CompanyValueCreateDto, CompanyValue>();
            CreateMap<CompanyValueUpdateDto, CompanyValue>();
            CreateMap<CompanyValue, CompanyValueGetAllDto>();
        }
    }
}
