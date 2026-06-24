using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.WhySafion;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class WhySafionService(IWhySafionRepository _repo, IMapper _mapper) : IWhySafionService
    {
        public async Task<WhySafion> CreateAsync(WhySafionCreateDto dto)
        {
            WhySafion data = _mapper.Map<WhySafion>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<WhySafion>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<WhySafionGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<WhySafionGetAllDto>>(datas);
        }

        public async Task<WhySafionGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<WhySafion>();
            return _mapper.Map<WhySafionGetAllDto>(data);
        }

        public async Task<WhySafion> UpdateAsync(int id, WhySafionUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<WhySafion>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
