using WarehouseManagementSystem.Models; // Используем DTO

namespace WarehouseManagementSystem.Bll.Interfaces
{
    public interface IBalanceService
    {
        Task<BalanceDto?> GetBalanceByIdAsync(int id);
        Task<List<BalanceDto>> GetAllBalancesAsync();
        Task<BalanceDto> CreateBalanceAsync(BalanceDto balanceDto);
        Task UpdateBalanceAsync(int id, BalanceDto balanceDto);
        Task DeleteBalanceAsync(int id);

        // Добавляем методы для управления количеством
        Task<BalanceDto> AddQuantityToBalanceAsync(int resourceId, int unitOfMeasureId, decimal quantityToAdd);
        Task<BalanceDto> SubtractQuantityFromBalanceAsync(int resourceId, int unitOfMeasureId, decimal quantityToSubtract);
        Task<BalanceDto?> GetBalanceByResourceAndUnitAsync(int resourceId, int unitOfMeasureId);
    }
}