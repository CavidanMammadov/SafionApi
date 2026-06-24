using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.ProgramPurpose;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Entities;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ProgramPurposeService(IProgramPurposeRepository _repo, IMapper _mapper) : IProgramPurposeService
    {
        public async Task<ProgramPurpose> CreateAsync(ProgramPurposeCreateDto dto)
        {
            ProgramPurpose data = _mapper.Map<ProgramPurpose>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ProgramPurpose>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ProgramPurposeGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ProgramPurposeGetAllDto>>(datas);
        }

        public async Task<ProgramPurposeGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ProgramPurpose>();
            return _mapper.Map<ProgramPurposeGetAllDto>(data);
        }

        public async Task<ProgramPurpose> UpdateAsync(int id, ProgramPurposeUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ProgramPurpose>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
