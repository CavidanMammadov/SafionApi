using AutoMapper;
using Safion.BL.DTOs.ProgramApplyment;
using Safion.Core.Repositories;

namespace Safion.API.Profiles
{
    public class ProgramApplymentProfile : Profile
    {
        public ProgramApplymentProfile()
        {
            CreateMap<ProgramApplymentCreateDto, ProgramApplyment>();
            CreateMap<ProgramApplymentUpdateDto, ProgramApplyment>();
            CreateMap<ProgramApplyment, ProgramApplymentGetAllDto>();
        }
    }
}
