using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Safion.BL.DTOs.ProgramApplyment;
using Safion.BL.Exceptions;
using Safion.BL.Services.Abstracts;
using Safion.Core.Repositories;

namespace Safion.BL.Services.Implements
{
    public class ProgramApplymentService(IProgramApplymentRepository _repo, IMapper _mapper) : IProgramApplymentService
    {
        public async Task<ProgramApplyment> CreateAsync(ProgramApplymentCreateDto dto)
        {
            ProgramApplyment data = _mapper.Map<ProgramApplyment>(dto);
            await _repo.AddAsync(data);
            await _repo.SaveAsync();
            return data;
        }

        public async Task DeleteAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ProgramApplyment>();
            await _repo.RemoveAsync(id);
            await _repo.SaveAsync();
        }

        public async Task<IEnumerable<ProgramApplymentGetAllDto>> GetAllAsync()
        {
            var datas = await _repo.GetAll().ToListAsync();
            return _mapper.Map<IEnumerable<ProgramApplymentGetAllDto>>(datas);
        }

        public async Task<ProgramApplymentGetAllDto> GetByIdAsync(int id)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ProgramApplyment>();
            return _mapper.Map<ProgramApplymentGetAllDto>(data);
        }

        public async Task<ProgramApplyment> UpdateAsync(int id, ProgramApplymentUpdateDto dto)
        {
            var data = await _repo.GetByIdAsync(id);
            if (data is null)
                throw new NotFoundException<ProgramApplyment>();
            _mapper.Map(dto, data);
            await _repo.SaveAsync();
            return data;
        }
    }
}
