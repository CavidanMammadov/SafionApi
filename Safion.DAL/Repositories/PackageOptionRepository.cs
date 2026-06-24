using Microsoft.EntityFrameworkCore;
using Safion.Core.Entities;
using Safion.Core.Repositories;
using Safion.DAL.Context;

namespace Safion.DAL.Repositories
{
    public class PackageOptionRepository : GenericRepository<PackageOption>, IPackageOptionRepository
    {
        private readonly SafionDbContext _context;
        public PackageOptionRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(x => x.PackageOptionId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(x => x.PackageOptionId == id).ExecuteDeleteAsync();
            return result > 0;
        }
    }
}
