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
    public class SectorRepository :GenericRepository<Sector>, ISectorRepository
    {
        private readonly SafionDbContext _context;
        public SectorRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(x => x.SectorId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(x => x.SectorId == id).ExecuteDeleteAsync();
            return result > 0;
        }
    }
}
