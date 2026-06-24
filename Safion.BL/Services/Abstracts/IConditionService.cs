using Safion.BL.DTOs.Condition;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IConditionService
    {
        Task<Condition> CreateAsync(ConditionCreateDto dto);
        Task<Condition> UpdateAsync(int id, ConditionUpdateDto dto);
        Task<IEnumerable<ConditionGetAllDto>> GetAllAsync();
        Task<ConditionGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
