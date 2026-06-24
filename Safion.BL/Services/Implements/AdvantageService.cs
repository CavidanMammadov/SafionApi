using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Advantage;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class AdvantageService(IAdvantageRepository _repo, IMapper _mapper) : IAdvantageService
    {
        public async Task<Advantage> CreateAsync(AdvantageCreateDto dto)
        {
            Advantage data = _mapper.Map<Advantage>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Advantage>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<AdvantageGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<AdvantageGetAllDto>>(datas);
        }

        public async Task<AdvantageGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Advantage>();
            return _mapper.Map<AdvantageGetAllDto>(data);
        }

        public async Task<Advantage> UpdateAsync(int id, AdvantageUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Advantage>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
