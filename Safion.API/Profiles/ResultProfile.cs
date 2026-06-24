using AutoMapper;
using Safion.BL.DTOs.Result;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class ResultProfile : Profile
    {
        public ResultProfile()
        {
            CreateMap<ResultCreateDto, Result>();
            CreateMap<ResultUpdateDto, Result>();
            CreateMap<Result, ResultGetAllDto>();
        }
    }
}
