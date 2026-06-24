using AutoMapper;
using Safion.BL.DTOs.ProgramPurpose;
using Safion.Core.Entities;

namespace Safion.API.Profiles
{
    public class ProgramPurposeProfile : Profile
    {
        public ProgramPurposeProfile()
        {
            CreateMap<ProgramPurposeCreateDto, ProgramPurpose>();
            CreateMap<ProgramPurposeUpdateDto, ProgramPurpose>();
            CreateMap<ProgramPurpose, ProgramPurposeGetAllDto>();
        }
    }
}
