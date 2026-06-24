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
    public class RiskFactorRepository :GenericRepository<RiskFactor>, IRiskFactorRepository
    {
        private readonly SafionDbContext _context;
        public RiskFactorRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(x => x.RiskFactorId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(x => x.RiskFactorId == id).ExecuteDeleteAsync();
            return result > 0;
        }
    }
}
