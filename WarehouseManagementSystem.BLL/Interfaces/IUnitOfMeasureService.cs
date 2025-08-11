using WarehouseManagementSystem.Dal.Models;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Bll.Interfaces
{
    public interface IUnitOfMeasureService
    {
        Task<UnitOfMeasureDto?> GetUnitOfMeasureByIdAsync(int id);
        Task<List<UnitOfMeasureDto>> GetAllUnitOfMeasuresAsync();
        Task<UnitOfMeasureDto> CreateUnitOfMeasureAsync(UnitOfMeasureDto unitOfMeasureDto);
        Task UpdateUnitOfMeasureAsync(int id, UnitOfMeasureDto unitOfMeasureDto);
        Task DeleteUnitOfMeasureAsync(int id);
    }
}