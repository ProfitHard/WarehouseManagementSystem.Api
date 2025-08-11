using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Interfaces
{
    public interface IUnitOfMeasureRepository
    {
        Task<UnitOfMeasure?> GetByIdAsync(int id);
        Task<List<UnitOfMeasure>> GetAllAsync();
        Task<UnitOfMeasure> AddAsync(UnitOfMeasure unitOfMeasure);
        Task UpdateAsync(UnitOfMeasure unitOfMeasure);
        Task DeleteAsync(int id);
    }
}