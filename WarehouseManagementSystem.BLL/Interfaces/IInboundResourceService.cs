using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Bll.Interfaces
{
    public interface IInboundResourceService
    {
        Task<InboundResource?> GetInboundResourceByIdAsync(int id);
        Task<List<InboundResource>> GetAllInboundResourcesAsync();
        Task<InboundResource> CreateInboundResourceAsync(InboundResource inboundResource);
        Task UpdateInboundResourceAsync(InboundResource inboundResource);
        Task DeleteInboundResourceAsync(int id);
    }
}