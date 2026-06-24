using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Solution;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class SolutionService(ISolutionRepository _repo, IMapper _mapper) : ISolutionService
    {
        public async Task<Solution> CreateAsync(SolutionCreateDto dto)
        {
            Solution data = _mapper.Map<Solution>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Solution>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<SolutionGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<SolutionGetAllDto>>(datas);
        }

        public async Task<SolutionGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Solution>();
            return _mapper.Map<SolutionGetAllDto>(data);
        }

        public async Task<Solution> UpdateAsync(int id, SolutionUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Solution>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
