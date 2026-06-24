using Safion.BL.DTOs.CompanyValue;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface ICompanyValueService
    {
        Task<CompanyValue> CreateAsync(CompanyValueCreateDto dto);
        Task<CompanyValue> UpdateAsync(int id, CompanyValueUpdateDto dto);
        Task<IEnumerable<CompanyValueGetAllDto>> GetAllAsync();
        Task<CompanyValueGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
