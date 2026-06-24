using Microsoft.EntityFrameworkCore;
using Safion.Core.Entities;
using Safion.Core.Repositories;
using Safion.DAL.Context;

namespace Safion.DAL.Repositories
{
    public class MissionVisionRepository :GenericRepository<MissionVision>, IMissionVisionRepository
    {
        private readonly SafionDbContext _context;
        public MissionVisionRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(x => x.MissionVisionId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(x => x.MissionVisionId == id).ExecuteDeleteAsync();
            return result > 0;
        }

    }
}
