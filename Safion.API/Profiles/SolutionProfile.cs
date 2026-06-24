using AutoMapper;
using Safion.BL.DTOs.Solution;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class SolutionProfile : Profile
    {
        public SolutionProfile()
        {
            CreateMap<SolutionCreateDto, Solution>();
            CreateMap<SolutionUpdateDto, Solution>();
            CreateMap<Solution, SolutionGetAllDto>();
        }
    }
}
