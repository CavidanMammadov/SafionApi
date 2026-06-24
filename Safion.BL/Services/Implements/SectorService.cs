using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Sector;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class SectorService(ISectorRepository _repo, IMapper _mapper) : ISectorService
    {
        public async Task<Sector> CreateAsync(SectorCreateDto dto)
        {
            Sector data = _mapper.Map<Sector>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Sector>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<SectorGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<SectorGetAllDto>>(datas);
        }

        public async Task<SectorGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Sector>();
            return _mapper.Map<SectorGetAllDto>(data);
        }

        public async Task<Sector> UpdateAsync(int id, SectorUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Sector>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
