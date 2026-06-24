using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Application;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ApplicationService(IApplicationRepository _repo, IMapper _mapper) : IApplicationService
    {
        public async Task<Application> CreateAsync(ApplicationCreateDto dto)
        {
            Application data = _mapper.Map<Application>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Application>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ApplicationGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ApplicationGetAllDto>>(datas);
        }

        public async Task<ApplicationGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Application>();
            return _mapper.Map<ApplicationGetAllDto>(data);
        }

        public async Task<Application> UpdateAsync(int id, ApplicationUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Application>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
