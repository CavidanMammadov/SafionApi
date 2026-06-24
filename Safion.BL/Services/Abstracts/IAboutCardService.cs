using Safion.BL.DTOs.AboutCard;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IAboutCardService
    {
        Task<AboutCard> CreateAsync(AboutCardCreateDto dto);
        Task<AboutCard> UpdateAsync(int id, AboutCardUpdateDto dto);
        Task<IEnumerable<AboutCardGetAllDto>> GetAllAsync();
        Task<AboutCardGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
