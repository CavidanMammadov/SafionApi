using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.AboutCard;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class AboutCardService(IAboutCardRepository _repo, IMapper _mapper) : IAboutCardService
    {
        public async Task<AboutCard> CreateAsync(AboutCardCreateDto dto)
        {
            AboutCard data = _mapper.Map<AboutCard>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<AboutCard>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<AboutCardGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<AboutCardGetAllDto>>(datas);
        }

        public async Task<AboutCardGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<AboutCard>();
            return _mapper.Map<AboutCardGetAllDto>(data);
        }

        public async Task<AboutCard> UpdateAsync(int id, AboutCardUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<AboutCard>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
