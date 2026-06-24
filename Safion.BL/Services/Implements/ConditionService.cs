using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Condition;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ConditionService(IConditionRepository _repo, IMapper _mapper) : IConditionService
    {
        public async Task<Condition> CreateAsync(ConditionCreateDto dto)
        {
            Condition data = _mapper.Map<Condition>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Condition>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ConditionGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ConditionGetAllDto>>(datas);
        }

        public async Task<ConditionGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Condition>();
            return _mapper.Map<ConditionGetAllDto>(data);
        }

        public async Task<Condition> UpdateAsync(int id, ConditionUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Condition>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
