using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.RiskFactor;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class RiskFactorService(IRiskFactorRepository _repo, IMapper _mapper) : IRiskFactorService
    {
        public async Task<RiskFactor> CreateAsync(RiskFactorCreateDto dto)
        {
            RiskFactor data = _mapper.Map<RiskFactor>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<RiskFactor>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<RiskFactorGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<RiskFactorGetAllDto>>(datas);
        }

        public async Task<RiskFactorGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<RiskFactor>();
            return _mapper.Map<RiskFactorGetAllDto>(data);
        }

        public async Task<RiskFactor> UpdateAsync(int id, RiskFactorUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<RiskFactor>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
