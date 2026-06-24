using Microsoft.EntityFrameworkCore;
using Safion.Core.Entities;
using Safion.Core.Repositories;
using Safion.DAL.Context;

namespace Safion.DAL.Repositories
{
    public class SolutionRepository :GenericRepository<Solution>, ISolutionRepository
    {
        private readonly SafionDbContext _context;
        public SolutionRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(x => x.SolutionId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(x => x.SolutionId == id).ExecuteDeleteAsync();
            return result > 0;
        }
    }
}
