using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.Package;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class PackageService(IPackageRepository _repo, IMapper _mapper) : IPackageService
    {
        public async Task<Package> CreateAsync(PackageCreateDto dto)
        {
            Package data = _mapper.Map<Package>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Package>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<PackageGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<PackageGetAllDto>>(datas);
        }

        public async Task<PackageGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Package>();
            return _mapper.Map<PackageGetAllDto>(data);
        }

        public async Task<Package> UpdateAsync(int id, PackageUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<Package>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
