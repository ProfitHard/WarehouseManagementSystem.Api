using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Interfaces
{
    public interface IResourceRepository
    {
        Task<Resource?> GetByIdAsync(int id);
        Task<List<Resource>> GetAllAsync();
        Task<Resource> AddAsync(Resource resource);
        Task UpdateAsync(Resource resource);
        Task DeleteAsync(int id);  // Или ArchiveAsync
    }
}