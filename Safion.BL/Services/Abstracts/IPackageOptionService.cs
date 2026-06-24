using Safion.BL.DTOs.PackageOption;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IPackageOptionService
    {
        Task<PackageOption> CreateAsync(PackageOptionCreateDto dto);
        Task<PackageOption> UpdateAsync(int id, PackageOptionUpdateDto dto);
        Task<IEnumerable<PackageOptionGetAllDto>> GetAllAsync();
        Task<PackageOptionGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
