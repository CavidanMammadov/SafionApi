using Safion.Core.Entities;
using Safion.Core.Repositories;
using Safion.DAL.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.DAL.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        private readonly SafionDbContext _context;

        public UserRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }

        public User GetCurrentUser()
        {
            throw new NotImplementedException();
        }

        public int GetCurrentUserId()
        {
            throw new NotImplementedException();
        }

        public async Task<User?> GetUserByUserNameAsync(string username)
        {
            return await Table.Where(t => t.UserUserName == username).FirstOrDefaultAsync();
        }

        public async Task<bool> IsExistAsync(int id)
      => await Table.AnyAsync(t => t.UserId == id);

        public async Task<bool> RemoveAsync(int id)
        {
            int result = await Table.Where(t => t.UserId == id).ExecuteDeleteAsync();
            return result > 0;
        }


    }
}
