using AutoMapper;
using Safion.BL.DTOs.Difficulty;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class DifficultyProfile : Profile
    {
        public DifficultyProfile()
        {
            CreateMap<DifficultyCreateDto, Difficulty>();
            CreateMap<DifficultyUpdateDto, Difficulty>();
            CreateMap<Difficulty, DifficultyGetAllDto>();
        }
    }
}
