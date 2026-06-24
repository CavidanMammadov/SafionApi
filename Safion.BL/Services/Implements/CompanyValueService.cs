using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.CompanyValue;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class CompanyValueService(ICompanyValueRepository _repo, IMapper _mapper) : ICompanyValueService
    {
        public async Task<CompanyValue> CreateAsync(CompanyValueCreateDto dto)
        {
            CompanyValue data = _mapper.Map<CompanyValue>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<CompanyValue>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<CompanyValueGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<CompanyValueGetAllDto>>(datas);
        }

        public async Task<CompanyValueGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<CompanyValue>();
            return _mapper.Map<CompanyValueGetAllDto>(data);
        }

        public async Task<CompanyValue> UpdateAsync(int id, CompanyValueUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<CompanyValue>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
