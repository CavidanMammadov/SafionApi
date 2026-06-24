using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Essence;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class EssenceService(IEssenceRepository _repo, IMapper _mapper) : IEssenceService
    {
        public async Task<Essence> CreateAsync(EssenceCreateDto dto)
        {
            Essence data = _mapper.Map<Essence>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Essence>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<EssenceGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<EssenceGetAllDto>>(datas);
        }

        public async Task<EssenceGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Essence>();
            return _mapper.Map<EssenceGetAllDto>(data);
        }

        public async Task<Essence> UpdateAsync(int id, EssenceUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Essence>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
