using Safion.BL.DTOs.Sector;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface ISectorService
    {
        Task<Sector> CreateAsync(SectorCreateDto dto);
        Task<Sector> UpdateAsync(int id, SectorUpdateDto dto);
        Task<IEnumerable<SectorGetAllDto>> GetAllAsync();
        Task<SectorGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
