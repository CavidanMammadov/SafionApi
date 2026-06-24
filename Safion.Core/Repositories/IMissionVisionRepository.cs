using Safion.Core.Entities;

namespace Safion.Core.Repositories
{
    public interface IMissionVisionRepository :IGenericRepository<MissionVision>
    {
        Task<bool> IsExistAsync(int id);
        Task<bool> RemoveAsync(int id);
    }
}
