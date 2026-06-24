using Safion.BL.DTOs.ContactInfo;
using Safion.Core.Entities;

namespace Safion.BL.Services.Abstracts
{
    public interface IContactInfoService
    {
        Task<ContactInfo> CreateAsync(ContactInfoCreateDto dto);
        Task<ContactInfo> UpdateAsync(int id, ContactInfoUpdateDto dto);
        Task<IEnumerable<ContactInfoGetAllDto>> GetAllAsync();
        Task<ContactInfoGetAllDto> GetByIdAsync(int id);
        Task DeleteAsync(int id);
    }
}
