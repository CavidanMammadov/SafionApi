using Microsoft.EntityFrameworkCore;
using Safion.Core.Entities;
using Safion.Core.Repositories;
using Safion.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.DAL.Repositories
{
    public class LandingRepository :GenericRepository<Landing>, ILandingRepository
    {
        private readonly SafionDbContext _context;
        public LandingRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(x => x.LandingId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(x => x.LandingId == id).ExecuteDeleteAsync();
            return result > 0;
        }
    }
}
