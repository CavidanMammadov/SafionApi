using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Result;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ResultService(IResultRepository _repo, IMapper _mapper) : IResultService
    {
        public async Task<Result> CreateAsync(ResultCreateDto dto)
        {
            Result data = _mapper.Map<Result>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Result>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ResultGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ResultGetAllDto>>(datas);
        }

        public async Task<ResultGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Result>();
            return _mapper.Map<ResultGetAllDto>(data);
        }

        public async Task<Result> UpdateAsync(int id, ResultUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Result>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
