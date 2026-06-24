using Microsoft.EntityFrameworkCore;
using Safion.Core.Repositories;
using Safion.DAL.Context;

namespace Safion.DAL.Repositories
{
    public class ProgramApplymentRepository :GenericRepository<ProgramApplyment>, IProgramApplymentRepository
    {
        private readonly SafionDbContext _context;
        public ProgramApplymentRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(x => x.ProgramApplymentId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(x => x.ProgramApplymentId == id).ExecuteDeleteAsync();
            return result > 0;
        }
    }
}
