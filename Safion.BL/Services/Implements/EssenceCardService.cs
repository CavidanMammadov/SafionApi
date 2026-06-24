using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.EssenceCard;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class EssenceCardService(IEssenceCardRepository _repo, IMapper _mapper) : IEssenceCardService
    {
        public async Task<EssenceCard> CreateAsync(EssenceCardCreateDto dto)
        {
            EssenceCard data = _mapper.Map<EssenceCard>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<EssenceCard>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<EssenceCardGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<EssenceCardGetAllDto>>(datas);
        }

        public async Task<EssenceCardGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<EssenceCard>();
            return _mapper.Map<EssenceCardGetAllDto>(data);
        }

        public async Task<EssenceCard> UpdateAsync(int id, EssenceCardUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<EssenceCard>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
