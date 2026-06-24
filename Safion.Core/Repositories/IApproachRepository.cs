using Safion.Core.Entities;

namespace Safion.Core.Repositories
{
    public interface IApproachRepository : IGenericRepository<Approach>
    {
        Task<bool> IsExistAsync(int id);
        Task<bool> RemoveAsync(int id);
    }
}
