using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Interfaces
{
    public interface IInboundResourceRepository
    {
        Task<InboundResource?> GetByIdAsync(int id);
        Task<List<InboundResource>> GetAllAsync();
        Task<InboundResource> AddAsync(InboundResource inboundResource);
        Task UpdateAsync(InboundResource inboundResource);
        Task DeleteAsync(int id);
    }
}