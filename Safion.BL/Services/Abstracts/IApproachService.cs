using Safion.BL.DTOs.Approach;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IApproachService
    {
        Task<Approach> CreateAsync(ApproachCreateDto dto);
        Task<Approach> UpdateAsync(int id, ApproachUpdateDto dto);
        Task<IEnumerable<ApproachGetAllDto>> GetAllAsync();
        Task<ApproachGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
