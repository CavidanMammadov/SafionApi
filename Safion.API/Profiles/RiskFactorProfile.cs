using AutoMapper;
using Safion.BL.DTOs.RiskFactor;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class RiskFactorProfile : Profile
    {
        public RiskFactorProfile()
        {
            CreateMap<RiskFactorCreateDto, RiskFactor>();
            CreateMap<RiskFactorUpdateDto, RiskFactor>();
            CreateMap<RiskFactor, RiskFactorGetAllDto>();
        }
    }
}
