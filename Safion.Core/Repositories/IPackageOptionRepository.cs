using Safion.Core.Entities;

namespace Safion.Core.Repositories
{
    public interface IPackageOptionRepository :IGenericRepository<PackageOption>
    {
        Task<bool> IsExistAsync(int id);
        Task<bool> RemoveAsync(int id);
    }
}
