using Safion.BL.DTOs.MissionVision;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IMissionVisionService
    {
        Task<MissionVision> CreateAsync(MissionVisionCreateDto dto);
        Task<MissionVision> UpdateAsync(int id, MissionVisionUpdateDto dto);
        Task<IEnumerable<MissionVisionGetAllDto>> GetAllAsync();
        Task<MissionVisionGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
