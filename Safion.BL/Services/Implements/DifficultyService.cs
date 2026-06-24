using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Difficulty;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class DifficultyService(IDifficultRepository _repo, IMapper _mapper) : IDifficultyService
    {
        public async Task<Difficulty> CreateAsync(DifficultyCreateDto dto)
        {
            Difficulty data = _mapper.Map<Difficulty>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Difficulty>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<DifficultyGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<DifficultyGetAllDto>>(datas);
        }

        public async Task<DifficultyGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Difficulty>();
            return _mapper.Map<DifficultyGetAllDto>(data);
        }

        public async Task<Difficulty> UpdateAsync(int id, DifficultyUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Difficulty>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
