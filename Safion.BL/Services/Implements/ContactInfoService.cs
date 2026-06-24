using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.ContactInfo;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ContactInfoService(IContactInfoRepository _repo, IMapper _mapper) : IContactInfoService
    {
        public async Task<ContactInfo> CreateAsync(ContactInfoCreateDto dto)
        {
            ContactInfo data = _mapper.Map<ContactInfo>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ContactInfo>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ContactInfoGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ContactInfoGetAllDto>>(datas);
        }

        public async Task<ContactInfoGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ContactInfo>();
            return _mapper.Map<ContactInfoGetAllDto>(data);
        }

        public async Task<ContactInfo> UpdateAsync(int id, ContactInfoUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ContactInfo>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
