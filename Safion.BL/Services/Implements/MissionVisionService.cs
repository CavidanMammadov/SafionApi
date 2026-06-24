using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.MissionVision;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class MissionVisionService(IMissionVisionRepository _repo, IMapper _mapper) : IMissionVisionService
    {
        public async Task<MissionVision> CreateAsync(MissionVisionCreateDto dto)
        {
            MissionVision data = _mapper.Map<MissionVision>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<MissionVision>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<MissionVisionGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<MissionVisionGetAllDto>>(datas);
        }

        public async Task<MissionVisionGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<MissionVision>();
            return _mapper.Map<MissionVisionGetAllDto>(data);
        }

        public async Task<MissionVision> UpdateAsync(int id, MissionVisionUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<MissionVision>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
