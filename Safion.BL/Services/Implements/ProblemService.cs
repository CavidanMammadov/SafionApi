using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Problem;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ProblemService(IProblemRepository _repo, IMapper _mapper) : IProblemService
    {
        public async Task<Problem> CreateAsync(ProblemCreateDto dto)
        {
            Problem data = _mapper.Map<Problem>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Problem>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ProblemGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ProblemGetAllDto>>(datas);
        }

        public async Task<ProblemGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Problem>();
            return _mapper.Map<ProblemGetAllDto>(data);
        }

        public async Task<Problem> UpdateAsync(int id, ProblemUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Problem>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
