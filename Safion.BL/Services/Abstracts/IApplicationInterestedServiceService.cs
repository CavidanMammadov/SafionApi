using Safion.BL.DTOs.ApplicationInterestedService;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IApplicationInterestedServiceService
    {
        Task<ApplicationInterestedService> CreateAsync(ApplicationInterestedServiceCreateDto dto);
        Task<ApplicationInterestedService> UpdateAsync(int id, ApplicationInterestedServiceUpdateDto dto);
        Task<IEnumerable<ApplicationInterestedServiceGetAllDto>> GetAllAsync();
        Task<ApplicationInterestedServiceGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
