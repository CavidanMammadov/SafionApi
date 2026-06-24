using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Landing;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class LandingService(ILandingRepository _repo, IMapper _mapper) : ILandingService
    {
        public async Task<Landing> CreateAsync(LandingCreateDto dto)
        {
            Landing data = _mapper.Map<Landing>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Landing>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<LandingGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<LandingGetAllDto>>(datas);
        }

        public async Task<LandingGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Landing>();
            return _mapper.Map<LandingGetAllDto>(data);
        }

        public async Task<Landing> UpdateAsync(int id, LandingUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Landing>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
