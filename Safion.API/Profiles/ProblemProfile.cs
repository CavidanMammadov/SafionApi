using AutoMapper;
using Safion.BL.DTOs.Problem;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class ProblemProfile : Profile
    {
        public ProblemProfile()
        {
            CreateMap<ProblemCreateDto, Problem>();
            CreateMap<ProblemUpdateDto, Problem>();
            CreateMap<Problem, ProblemGetAllDto>();
        }
    }
}
