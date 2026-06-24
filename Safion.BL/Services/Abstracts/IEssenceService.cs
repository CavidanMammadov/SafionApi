using Safion.BL.DTOs.Essence;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IEssenceService
    {
        Task<Essence> CreateAsync(EssenceCreateDto dto);
        Task<Essence> UpdateAsync(int id, EssenceUpdateDto dto);
        Task<IEnumerable<EssenceGetAllDto>> GetAllAsync();
        Task<EssenceGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
