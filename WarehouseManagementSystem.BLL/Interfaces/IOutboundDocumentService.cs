using WarehouseManagementSystem.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WarehouseManagementSystem.Bll.Interfaces
{
    public interface IOutboundDocumentService
    {
        Task<OutboundDocumentDto?> GetOutboundDocumentByIdAsync(int id);
        Task<List<OutboundDocumentDto>> GetAllOutboundDocumentsAsync();
        Task<OutboundDocumentDto> CreateOutboundDocumentAsync(OutboundDocumentDto outboundDocumentDto);
        Task UpdateOutboundDocumentAsync(int id, OutboundDocumentDto outboundDocumentDto);
        Task DeleteOutboundDocumentAsync(int id); // Или CancelOutboundDocumentAsync

        // Добавляем методы для работы с позициями документа и проведения
        Task<OutboundResourceDto> AddOutboundResourceAsync(int documentId, OutboundResourceDto outboundResourceDto);
        Task UpdateOutboundResourceAsync(int documentId, int outboundResourceId, OutboundResourceDto outboundResourceDto);
        Task DeleteOutboundResourceAsync(int documentId, int outboundResourceId);
        Task ProcessOutboundDocumentAsync(int documentId); // Метод для проведения документа (отгрузки)
        // Task CancelOutboundDocumentAsync(int documentId); // Опционально: для отмены проведенного документа
    }
}