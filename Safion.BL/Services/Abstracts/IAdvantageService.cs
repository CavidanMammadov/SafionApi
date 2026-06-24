using Safion.BL.DTOs.Advantage;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IAdvantageService
    {
        Task<Advantage> CreateAsync(AdvantageCreateDto dto);
        Task<Advantage> UpdateAsync(int id, AdvantageUpdateDto dto);
        Task<IEnumerable<AdvantageGetAllDto>> GetAllAsync();
        Task<AdvantageGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
