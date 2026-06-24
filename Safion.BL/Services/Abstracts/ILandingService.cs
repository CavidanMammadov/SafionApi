using Safion.BL.DTOs.Landing;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface ILandingService
    {
        Task<Landing> CreateAsync(LandingCreateDto dto);
        Task<Landing> UpdateAsync(int id, LandingUpdateDto dto);
        Task<IEnumerable<LandingGetAllDto>> GetAllAsync();
        Task<LandingGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
