using Safion.BL.DTOs.ProgramPurpose;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IProgramPurposeService
    {
        Task<ProgramPurpose> CreateAsync(ProgramPurposeCreateDto dto);
        Task<ProgramPurpose> UpdateAsync(int id, ProgramPurposeUpdateDto dto);
        Task<IEnumerable<ProgramPurposeGetAllDto>> GetAllAsync();
        Task<ProgramPurposeGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
