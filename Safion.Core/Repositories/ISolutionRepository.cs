using Safion.Core.Entities;

namespace Safion.Core.Repositories
{
    public interface ISolutionRepository :IGenericRepository<Solution>
    {
        Task<bool> IsExistAsync(int id);
        Task<bool> RemoveAsync(int id);
    }
}
