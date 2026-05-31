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
    public class RefreshTokenRepository : GenericRepository<RefreshToken>, IRefreshTokenRepository
    {
        private readonly SafionDbContext _context;
        public RefreshTokenRepository(SafionDbContext context) : base(context)
        {
            _context = context;
        }
        public async Task AddAsync(RefreshToken token)
        {
            await Table.AddAsync(token);
            await _context.SaveChangesAsync();
        }
        public async Task<RefreshToken?> GetByTokenAsync(string token)
        {
            return await Table
                .FirstOrDefaultAsync(x => x.RefreshTokenToken == token);
        }

        public async Task<List<RefreshToken>> GetUserTokensAsync(int userId)
        {
            return await Table
                .Where(x => x.RefreshTokenUserId == userId && !x.RefreshTokenIsRevoked)
                .ToListAsync();
        }

        public async Task UpdateAsync(RefreshToken token)
        {
            Table.Update(token);
            await _context.SaveChangesAsync();
        }

    }
}
