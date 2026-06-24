using Microsoft.EntityFrameworkCore;
using Safion.Core.Entities;
using Safion.Core.Repositories;
using Safion.DAL.Context;

namespace Safion.DAL.Repositories
{
    public class PackageRepository : GenericRepository<Package>, IPackageRepository
    {
        private readonly SafionDbContext _context;
        public PackageRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(x => x.PackageId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(x => x.PackageId == id).ExecuteDeleteAsync();
            return result > 0;
        }
    }
}
