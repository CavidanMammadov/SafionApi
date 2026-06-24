using AutoMapper;
using Safion.BL.DTOs.Condition;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class ConditionProfile : Profile
    {
        public ConditionProfile()
        {
            CreateMap<ConditionCreateDto, Condition>();
            CreateMap<ConditionUpdateDto, Condition>();
            CreateMap<Condition, ConditionGetAllDto>();
        }
    }
}
