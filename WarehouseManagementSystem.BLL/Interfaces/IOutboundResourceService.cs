using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Bll.Interfaces
{
    public interface IOutboundResourceService
    {
        Task<OutboundResource?> GetOutboundResourceByIdAsync(int id);
        Task<List<OutboundResource>> GetAllOutboundResourcesAsync();
        Task<OutboundResource> CreateOutboundResourceAsync(OutboundResource outboundResource);
        Task UpdateOutboundResourceAsync(OutboundResource outboundResource);
        Task DeleteOutboundResourceAsync(int id);
    }
}