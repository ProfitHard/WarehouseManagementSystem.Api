using AutoMapper;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Bll.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly IMapper _mapper;

        public CustomerService(ICustomerRepository customerRepository, IMapper mapper)
        {
            _customerRepository = customerRepository;
            _mapper = mapper;
        }

        public async Task<CustomerDto?> GetCustomerByIdAsync(int id)
        {
            var customer = await _customerRepository.GetByIdAsync(id);
            return _mapper.Map<CustomerDto>(customer);
        }

        public async Task<List<CustomerDto>> GetAllCustomersAsync()
        {
            var customers = await _customerRepository.GetAllAsync();
            return _mapper.Map<List<CustomerDto>>(customers);
        }

        public async Task<CustomerDto> CreateCustomerAsync(CustomerDto customerDto)
        {
            // Бизнес-логика:  Можно добавить проверки, например, на уникальность имени.
            var customerEntity = _mapper.Map<Customer>(customerDto);
            var createdCustomer = await _customerRepository.AddAsync(customerEntity);
            return _mapper.Map<CustomerDto>(createdCustomer);
        }

        public async Task UpdateCustomerAsync(int id, CustomerDto customerDto)
        {
            var existingCustomer = await _customerRepository.GetByIdAsync(id);
            if (existingCustomer == null)
            {
                throw new ArgumentException($"Customer with id {id} not found");
            }
            _mapper.Map(customerDto, existingCustomer);
            await _customerRepository.UpdateAsync(existingCustomer);
        }

        public async Task DeleteCustomerAsync(int id) // Or Archive/Deactivate
        {
            await _customerRepository.DeleteAsync(id); //  Or, implement Archive here with additional logic, and change interface
        }
    }
}