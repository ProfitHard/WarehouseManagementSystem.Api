using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Interfaces
{
    public interface IOutboundDocumentRepository
    {
        Task<OutboundDocument?> GetByIdAsync(int id);
        Task<List<OutboundDocument>> GetAllAsync();
        Task<OutboundDocument> AddAsync(OutboundDocument outboundDocument);
        Task UpdateAsync(OutboundDocument outboundDocument);
        Task DeleteAsync(int id);
    }
}