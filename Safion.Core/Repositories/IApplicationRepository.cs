using Safion.Core.Entities;
namespace Safion.Core.Repositories
{
    public interface IApplicationRepository :IGenericRepository<Application>
    {
        Task<bool> IsExistAsync(int id);
        Task<bool> RemoveAsync(int id);
    }
}
