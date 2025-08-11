using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Interfaces
{
    public interface IInboundDocumentRepository
    {
        Task<InboundDocument?> GetByIdAsync(int id);
        Task<List<InboundDocument>> GetAllAsync();
        Task<InboundDocument> AddAsync(InboundDocument inboundDocument);
        Task UpdateAsync(InboundDocument inboundDocument);
        Task DeleteAsync(int id);
    }
}