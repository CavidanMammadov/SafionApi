using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Safion.Core.Repositories
{
    public interface IGenericRepository<T> where T : class, new()
    {
        Task AddAsync(T entity);    
        Task AddRangeAsync(IEnumerable<T> entities);
        IQueryable<T> GetAll();
        IQueryable<T> GetWhere(Func<T, bool> expression);
        void Remove(T entity);
        Task<int> SaveAsync();
        Task<T?> GetByIdAsync(int id);

    }
}
