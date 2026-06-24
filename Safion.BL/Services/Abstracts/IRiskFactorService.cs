using Safion.BL.DTOs.RiskFactor;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IRiskFactorService
    {
        Task<RiskFactor> CreateAsync(RiskFactorCreateDto dto);
        Task<RiskFactor> UpdateAsync(int id, RiskFactorUpdateDto dto);
        Task<IEnumerable<RiskFactorGetAllDto>> GetAllAsync();
        Task<RiskFactorGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
