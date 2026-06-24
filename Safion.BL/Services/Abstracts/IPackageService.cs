using Safion.BL.DTOs.Package;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IPackageService
    {
        Task<Package> CreateAsync(PackageCreateDto dto);
        Task<Package> UpdateAsync(int id, PackageUpdateDto dto);
        Task<IEnumerable<PackageGetAllDto>> GetAllAsync();
        Task<PackageGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
