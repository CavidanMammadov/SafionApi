using Safion.BL.DTOs.Difficulty;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IDifficultyService
    {
        Task<Difficulty> CreateAsync(DifficultyCreateDto dto);
        Task<Difficulty> UpdateAsync(int id, DifficultyUpdateDto dto);
        Task<IEnumerable<DifficultyGetAllDto>> GetAllAsync();
        Task<DifficultyGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
