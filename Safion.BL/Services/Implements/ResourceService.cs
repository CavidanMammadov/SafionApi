using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Resource;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ResourceService(IResourceRepository _repo, IMapper _mapper) : IResourceService
    {
        public async Task<Resource> CreateAsync(ResourceCreateDto dto)
        {
            Resource data = _mapper.Map<Resource>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Resource>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ResourceGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ResourceGetAllDto>>(datas);
        }

        public async Task<ResourceGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Resource>();
            return _mapper.Map<ResourceGetAllDto>(data);
        }

        public async Task<Resource> UpdateAsync(int id, ResourceUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Resource>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
