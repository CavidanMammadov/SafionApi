using Safion.Core.Entities;

namespace Safion.Core.Repositories
{
    public interface IRiskFactorRepository :IGenericRepository<RiskFactor>
    {
        Task<bool> IsExistAsync(int id);
        Task<bool> RemoveAsync(int id);
    }
}
