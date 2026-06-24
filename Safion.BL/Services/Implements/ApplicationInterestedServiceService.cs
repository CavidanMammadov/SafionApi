using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.ApplicationInterestedService;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ApplicationInterestedServiceService(IApplicationInterestedServiceRepository _repo, IMapper _mapper) : IApplicationInterestedServiceService
    {
        public async Task<ApplicationInterestedService> CreateAsync(ApplicationInterestedServiceCreateDto dto)
        {
            ApplicationInterestedService data = _mapper.Map<ApplicationInterestedService>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ApplicationInterestedService>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ApplicationInterestedServiceGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ApplicationInterestedServiceGetAllDto>>(datas);
        }

        public async Task<ApplicationInterestedServiceGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ApplicationInterestedService>();
            return _mapper.Map<ApplicationInterestedServiceGetAllDto>(data);
        }

        public async Task<ApplicationInterestedService> UpdateAsync(int id, ApplicationInterestedServiceUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ApplicationInterestedService>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
