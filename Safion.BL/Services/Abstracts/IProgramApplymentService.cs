using Safion.BL.DTOs.ProgramApplyment;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Abstracts
{
    public interface IProgramApplymentService
    {
        Task<ProgramApplyment> CreateAsync(ProgramApplymentCreateDto dto);
        Task<ProgramApplyment> UpdateAsync(int id, ProgramApplymentUpdateDto dto);
        Task<IEnumerable<ProgramApplymentGetAllDto>> GetAllAsync();
        Task<ProgramApplymentGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
