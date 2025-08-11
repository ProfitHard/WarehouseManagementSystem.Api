using WarehouseManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Bll.Interfaces
{
    public interface IInboundDocumentService
    {
        Task<InboundDocumentDto?> GetInboundDocumentByIdAsync(int id);
        Task<List<InboundDocumentDto>> GetAllInboundDocumentsAsync();
        Task<InboundDocumentDto> CreateInboundDocumentAsync(InboundDocumentDto inboundDocumentDto);
        Task UpdateInboundDocumentAsync(int id, InboundDocumentDto inboundDocumentDto);
        Task DeleteInboundDocumentAsync(int id);

        // Добавляем методы для работы с позициями документа и проведения
        Task<InboundResourceDto> AddInboundResourceAsync(int documentId, InboundResourceDto inboundResourceDto);
        Task UpdateInboundResourceAsync(int documentId, int inboundResourceId, InboundResourceDto inboundResourceDto);
        Task DeleteInboundResourceAsync(int documentId, int inboundResourceId);
        Task ProcessInboundDocumentAsync(int documentId); // Метод для проведения документа
    }
}
