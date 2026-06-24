using Safion.BL.DTOs.Problem;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IProblemService
    {
        Task<Problem> CreateAsync(ProblemCreateDto dto);
        Task<Problem> UpdateAsync(int id, ProblemUpdateDto dto);
        Task<IEnumerable<ProblemGetAllDto>> GetAllAsync();
        Task<ProblemGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
