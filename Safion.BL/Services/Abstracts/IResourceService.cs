using Safion.BL.DTOs.Resource;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IResourceService
    {
        Task<Resource> CreateAsync(ResourceCreateDto dto);
        Task<Resource> UpdateAsync(int id, ResourceUpdateDto dto);
        Task<IEnumerable<ResourceGetAllDto>> GetAllAsync();
        Task<ResourceGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
