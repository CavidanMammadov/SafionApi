using Safion.BL.DTOs.SocialMedia;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface ISocialMediaService
    {
        Task<SocialMedia> CreateAsync(SocialMediaCreateDto dto);
        Task<SocialMedia> UpdateAsync(int id, SocialMediaUpdateDto dto);
        Task<IEnumerable<SocialMediaGetAllDto>> GetAllAsync();
        Task<SocialMediaGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
