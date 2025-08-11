using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Interfaces
{
    public interface IOutboundResourceRepository
    {
        Task<OutboundResource?> GetByIdAsync(int id);
        Task<List<OutboundResource>> GetAllAsync();
        Task<OutboundResource> AddAsync(OutboundResource outboundResource);
        Task UpdateAsync(OutboundResource outboundResource);
        Task DeleteAsync(int id);
    }
}