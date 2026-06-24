using Safion.BL.DTOs.Application;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IApplicationService
    {
        Task<Application> CreateAsync(ApplicationCreateDto dto);
        Task<Application> UpdateAsync(int id, ApplicationUpdateDto dto);
        Task<IEnumerable<ApplicationGetAllDto>> GetAllAsync();
        Task<ApplicationGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
