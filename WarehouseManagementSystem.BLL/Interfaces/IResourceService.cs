using WarehouseManagementSystem.Dal.Models;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Bll.Interfaces
{
    public interface IResourceService
    {
        Task<ResourceDto?> GetResourceByIdAsync(int id);
        Task<List<ResourceDto>> GetAllResourcesAsync();
        Task<ResourceDto> CreateResourceAsync(ResourceDto resourceDto);
        Task UpdateResourceAsync(int id, ResourceDto resourceDto); // Теперь принимаем ID отдельно
        Task ArchiveResourceAsync(int id); // Changed to Archive, not direct Delete
    }
}
