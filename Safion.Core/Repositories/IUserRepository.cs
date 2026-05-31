using Safion.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Repositories
{
    public interface IUserRepository : IGenericRepository<User>
    {
        Task<bool> IsExistAsync(int id);
        Task<bool> RemoveAsync(int id);

        Task<User?> GetUserByUserNameAsync(string username);
        User GetCurrentUser();
        int GetCurrentUserId();
    }
}
