using Safion.BL.DTOs.EssenceCard;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IEssenceCardService
    {
        Task<EssenceCard> CreateAsync(EssenceCardCreateDto dto);
        Task<EssenceCard> UpdateAsync(int id, EssenceCardUpdateDto dto);
        Task<IEnumerable<EssenceCardGetAllDto>> GetAllAsync();
        Task<EssenceCardGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
