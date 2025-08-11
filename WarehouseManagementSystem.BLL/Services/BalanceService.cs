using AutoMapper;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Bll.Services
{
    public class BalanceService : IBalanceService
    {
        private readonly IBalanceRepository _balanceRepository;
        private readonly IResourceRepository _resourceRepository; // Для проверки существования Resource
        private readonly IUnitOfMeasureRepository _unitOfMeasureRepository; // Для проверки существования UnitOfMeasure
        private readonly IMapper _mapper;

        public BalanceService(
            IBalanceRepository balanceRepository,
            IResourceRepository resourceRepository,
            IUnitOfMeasureRepository unitOfMeasureRepository,
            IMapper mapper)
        {
            _balanceRepository = balanceRepository;
            _resourceRepository = resourceRepository;
            _unitOfMeasureRepository = unitOfMeasureRepository;
            _mapper = mapper;
        }

        public async Task<BalanceDto?> GetBalanceByIdAsync(int id)
        {
            var balance = await _balanceRepository.GetByIdAsync(id);
            return _mapper.Map<BalanceDto>(balance);
        }

        public async Task<BalanceDto?> GetBalanceByResourceAndUnitAsync(int resourceId, int unitOfMeasureId)
        {
            var balance = await _balanceRepository.GetBalanceByResourceAndUnitAsync(resourceId, unitOfMeasureId);
            return _mapper.Map<BalanceDto>(balance);
        }

        public async Task<List<BalanceDto>> GetAllBalancesAsync()
        {
            var balances = await _balanceRepository.GetAllAsync();
            return _mapper.Map<List<BalanceDto>>(balances);
        }

        public async Task<BalanceDto> CreateBalanceAsync(BalanceDto balanceDto)
        {
            // Бизнес-логика: проверка существования Resource и UnitOfMeasure
            var resourceExists = await _resourceRepository.GetByIdAsync(balanceDto.ResourceId);
            if (resourceExists == null)
            {
                throw new ArgumentException($"Resource with ID {balanceDto.ResourceId} not found.");
            }

            var unitExists = await _unitOfMeasureRepository.GetByIdAsync(balanceDto.UnitOfMeasureId);
            if (unitExists == null)
            {
                throw new ArgumentException($"UnitOfMeasure with ID {balanceDto.UnitOfMeasureId} not found.");
            }

            // Проверка, существует ли уже баланс для этой комбинации ResourceId и UnitOfMeasureId
            var existingBalance = await _balanceRepository.GetBalanceByResourceAndUnitAsync(balanceDto.ResourceId, balanceDto.UnitOfMeasureId);
            if (existingBalance != null)
            {
                throw new ArgumentException($"Balance for Resource ID {balanceDto.ResourceId} and Unit ID {balanceDto.UnitOfMeasureId} already exists. Use Update or Quantity adjustment methods.");
            }

            var balanceEntity = _mapper.Map<Balance>(balanceDto);
            var createdBalance = await _balanceRepository.AddAsync(balanceEntity);
            return _mapper.Map<BalanceDto>(createdBalance);
        }

        public async Task UpdateBalanceAsync(int id, BalanceDto balanceDto)
        {
            var existingBalance = await _balanceRepository.GetByIdAsync(id);
            if (existingBalance == null)
            {
                throw new ArgumentException($"Balance with ID {id} not found.");
            }

            // Бизнес-логика: предотвращаем изменение ResourceId/UnitOfMeasureId через Update
            if (existingBalance.ResourceId != balanceDto.ResourceId || existingBalance.UnitOfMeasureId != balanceDto.UnitOfMeasureId)
            {
                throw new InvalidOperationException("Cannot change ResourceId or UnitOfMeasureId of an existing Balance.");
            }

            _mapper.Map(balanceDto, existingBalance); // Маппинг обновленных данных
            await _balanceRepository.UpdateAsync(existingBalance);
        }

        public async Task DeleteBalanceAsync(int id)
        {
            var balanceToDelete = await _balanceRepository.GetByIdAsync(id);
            if (balanceToDelete == null)
            {
                throw new ArgumentException($"Balance with ID {id} not found.");
            }

            if (balanceToDelete.Quantity > 0)
            {
                throw new InvalidOperationException($"Cannot delete balance with ID {id} because its quantity is not zero. Current quantity: {balanceToDelete.Quantity}.");
            }
            await _balanceRepository.DeleteAsync(id);
        }

        public async Task<BalanceDto> AddQuantityToBalanceAsync(int resourceId, int unitOfMeasureId, decimal quantityToAdd)
        {
            if (quantityToAdd <= 0)
            {
                throw new ArgumentException("Quantity to add must be greater than zero.");
            }

            var balance = await _balanceRepository.GetBalanceByResourceAndUnitAsync(resourceId, unitOfMeasureId);

            if (balance == null)
            {
                // Если баланса нет, создаем новый
                var newBalance = new BalanceDto
                {
                    ResourceId = resourceId,
                    UnitOfMeasureId = unitOfMeasureId,
                    Quantity = quantityToAdd
                };
                return await CreateBalanceAsync(newBalance);
            }
            else
            {
                balance.Quantity += quantityToAdd;
                await _balanceRepository.UpdateAsync(balance);
                return _mapper.Map<BalanceDto>(balance);
            }
        }

        public async Task<BalanceDto> SubtractQuantityFromBalanceAsync(int resourceId, int unitOfMeasureId, decimal quantityToSubtract)
        {
            if (quantityToSubtract <= 0)
            {
                throw new ArgumentException("Quantity to subtract must be greater than zero.");
            }

            var balance = await _balanceRepository.GetBalanceByResourceAndUnitAsync(resourceId, unitOfMeasureId);

            if (balance == null || balance.Quantity < quantityToSubtract)
            {
                throw new InvalidOperationException($"Insufficient stock for Resource ID {resourceId} and Unit ID {unitOfMeasureId}. Available: {balance?.Quantity ?? 0}, Requested: {quantityToSubtract}.");
            }

            balance.Quantity -= quantityToSubtract;
            await _balanceRepository.UpdateAsync(balance);
            return _mapper.Map<BalanceDto>(balance);
        }
    }
}