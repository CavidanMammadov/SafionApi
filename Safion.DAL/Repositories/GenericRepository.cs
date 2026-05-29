using Microsoft.EntityFrameworkCore;
using Safion.Core.Repositories;
using Safion.DAL.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.DAL.Repositories
{
    public class GenericRepository<T>(SafionDbContext _context) : IGenericRepository<T> where T : class, new()
    {
        protected DbSet<T> Table => _context.Set<T>();

        public async Task AddAsync(T entity)
        {
            await Table.AddAsync(entity);
        }

        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _context.Set<T>().AddRangeAsync(entities);
        }

        public IQueryable<T> GetAll()
                       => Table.AsQueryable();


        public async Task<T?> GetByIdAsync(int id)
                             => await Table.FindAsync(id);

        public IQueryable<T> GetWhere(Func<T, bool> expression)
                                 => Table.Where(expression).AsQueryable();

        public void Remove(T entity)
                                => Table.Remove(entity);

        public async Task<int> SaveAsync()
                       => await _context.SaveChangesAsync();
    }
}
