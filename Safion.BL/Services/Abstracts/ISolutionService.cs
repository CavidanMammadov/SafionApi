using Safion.BL.DTOs.Solution;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface ISolutionService
    {
        Task<Solution> CreateAsync(SolutionCreateDto dto);
        Task<Solution> UpdateAsync(int id, SolutionUpdateDto dto);
        Task<IEnumerable<SolutionGetAllDto>> GetAllAsync();
        Task<SolutionGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
