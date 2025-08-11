using WarehouseManagementSystem.Models; // Используем DTO

namespace WarehouseManagementSystem.Bll.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerDto?> GetCustomerByIdAsync(int id);
        Task<List<CustomerDto>> GetAllCustomersAsync();
        Task<CustomerDto> CreateCustomerAsync(CustomerDto customerDto);
        Task UpdateCustomerAsync(int id, CustomerDto customerDto);
        Task DeleteCustomerAsync(int id); // Or Archive/Deactivate
    }
}