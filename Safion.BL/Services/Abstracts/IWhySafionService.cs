using Safion.BL.DTOs.WhySafion;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IWhySafionService
    {
        Task<WhySafion> CreateAsync(WhySafionCreateDto dto);
        Task<WhySafion> UpdateAsync(int id, WhySafionUpdateDto dto);
        Task<IEnumerable<WhySafionGetAllDto>> GetAllAsync();
        Task<WhySafionGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
