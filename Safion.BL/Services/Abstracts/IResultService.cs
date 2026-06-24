using Safion.BL.DTOs.Result;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IResultService
    {
        Task<Result> CreateAsync(ResultCreateDto dto);
        Task<Result> UpdateAsync(int id, ResultUpdateDto dto);
        Task<IEnumerable<ResultGetAllDto>> GetAllAsync();
        Task<ResultGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
