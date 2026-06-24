using Microsoft.EntityFrameworkCore;
using Safion.Core.Entities;
using Safion.Core.Repositories;
using Safion.DAL.Context;

namespace Safion.DAL.Repositories
{
    public class ContactInfoRepository :GenericRepository<ContactInfo>, IContactInfoRepository
    {
        private readonly SafionDbContext _context;
        public ContactInfoRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(x => x.ContactInfoId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(x => x.ContactInfoId == id).ExecuteDeleteAsync();
            return result > 0;
        }
    }
}
