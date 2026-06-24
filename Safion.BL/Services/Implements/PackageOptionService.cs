using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.PackageOption;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class PackageOptionService(IPackageOptionRepository _repo, IMapper _mapper) : IPackageOptionService
    {
        public async Task<PackageOption> CreateAsync(PackageOptionCreateDto dto)
        {
            PackageOption data = _mapper.Map<PackageOption>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<PackageOption>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<PackageOptionGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<PackageOptionGetAllDto>>(datas);
        }

        public async Task<PackageOptionGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<PackageOption>();
            return _mapper.Map<PackageOptionGetAllDto>(data);
        }

        public async Task<PackageOption> UpdateAsync(int id, PackageOptionUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<PackageOption>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
