using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Interfaces
{
    public interface IBalanceRepository
    {
        Task<Balance?> GetByIdAsync(int id);
        Task<List<Balance>> GetAllAsync();
        Task<Balance> AddAsync(Balance balance);
        Task UpdateAsync(Balance balance);
        Task DeleteAsync(int id);
        Task<Balance?> GetBalanceByResourceAndUnitAsync(int resourceId, int unitId); // Метод для поиска баланса по ResourceId и UnitOfMeasureId
    }
}