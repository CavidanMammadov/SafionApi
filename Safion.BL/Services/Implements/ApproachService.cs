using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Approach;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ApproachService(IApproachRepository _repo, IMapper _mapper) : IApproachService
    {
        public async Task<Approach> CreateAsync(ApproachCreateDto dto)
        {
            Approach data = _mapper.Map<Approach>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Approach>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ApproachGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ApproachGetAllDto>>(datas);
        }

        public async Task<ApproachGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Approach>();
            return _mapper.Map<ApproachGetAllDto>(data);
        }

        public async Task<Approach> UpdateAsync(int id, ApproachUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Approach>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
