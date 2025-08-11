using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Dal; // Для ApplicationDbContext и транзакций
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Bll.Services
{
    public class OutboundDocumentService : IOutboundDocumentService
    {
        private readonly IOutboundDocumentRepository _outboundDocumentRepository;
        private readonly IOutboundResourceRepository _outboundResourceRepository;
        private readonly IBalanceService _balanceService; // Инжектируем сервис баланса
        private readonly ICustomerRepository _customerRepository; // Для проверки существования Customer
        private readonly IResourceRepository _resourceRepository; // Для проверки существования Resource в OutboundResource
        private readonly IUnitOfMeasureRepository _unitOfMeasureRepository; // Для проверки существования UnitOfMeasure в OutboundResource
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _dbContext; // Для ручного управления транзакциями

        public OutboundDocumentService(
            IOutboundDocumentRepository outboundDocumentRepository,
            IOutboundResourceRepository outboundResourceRepository,
            IBalanceService balanceService,
            ICustomerRepository customerRepository,
            IResourceRepository resourceRepository,
            IUnitOfMeasureRepository unitOfMeasureRepository,
            IMapper mapper,
            ApplicationDbContext dbContext)
        {
            _outboundDocumentRepository = outboundDocumentRepository;
            _outboundResourceRepository = outboundResourceRepository;
            _balanceService = balanceService;
            _customerRepository = customerRepository;
            _resourceRepository = resourceRepository;
            _unitOfMeasureRepository = unitOfMeasureRepository;
            _mapper = mapper;
            _dbContext = dbContext;
        }

        public async Task<OutboundDocumentDto?> GetOutboundDocumentByIdAsync(int id)
        {
            var document = await _outboundDocumentRepository.GetByIdAsync(id);
            return _mapper.Map<OutboundDocumentDto>(document);
        }

        public async Task<List<OutboundDocumentDto>> GetAllOutboundDocumentsAsync()
        {
            var documents = await _outboundDocumentRepository.GetAllAsync();
            return _mapper.Map<List<OutboundDocumentDto>>(documents);
        }

        public async Task<OutboundDocumentDto> CreateOutboundDocumentAsync(OutboundDocumentDto outboundDocumentDto)
        {
            // Бизнес-логика: Проверка CustomerId
            if (outboundDocumentDto.CustomerId > 0) // Если CustomerId указан
            {
                var customerExists = await _customerRepository.GetByIdAsync(outboundDocumentDto.CustomerId);
                if (customerExists == null)
                {
                    throw new ArgumentException($"Customer with ID {outboundDocumentDto.CustomerId} not found.");
                }
            }

            // Устанавливаем статус "Новый" по умолчанию
            outboundDocumentDto.State = OutboundDocumentState.New;

            var documentEntity = _mapper.Map<OutboundDocument>(outboundDocumentDto);
            var createdDocument = await _outboundDocumentRepository.AddAsync(documentEntity);
            return _mapper.Map<OutboundDocumentDto>(createdDocument);
        }

        public async Task UpdateOutboundDocumentAsync(int id, OutboundDocumentDto outboundDocumentDto)
        {
            var existingDocument = await _outboundDocumentRepository.GetByIdAsync(id);
            if (existingDocument == null)
            {
                throw new ArgumentException($"Outbound Document with ID {id} not found.");
            }

            // Бизнес-логика: нельзя изменять проведенный документ
            if (existingDocument.State == OutboundDocumentState.Shipped || existingDocument.State == OutboundDocumentState.Canceled)
            {
                throw new InvalidOperationException($"Cannot update outbound document with ID {id} in state {existingDocument.State}.");
            }

            // Проверка CustomerId при обновлении
            if (outboundDocumentDto.CustomerId > 0)
            {
                var customerExists = await _customerRepository.GetByIdAsync(outboundDocumentDto.CustomerId);
                if (customerExists == null)
                {
                    throw new ArgumentException($"Customer with ID {outboundDocumentDto.CustomerId} not found.");
                }
            }

            _mapper.Map(outboundDocumentDto, existingDocument);
            await _outboundDocumentRepository.UpdateAsync(existingDocument);
        }

        public async Task DeleteOutboundDocumentAsync(int id)
        {
            var documentToDelete = await _outboundDocumentRepository.GetByIdAsync(id);
            if (documentToDelete == null)
            {
                throw new ArgumentException($"Outbound Document with ID {id} not found.");
            }

            // Бизнес-логика: нельзя удалять проведенный или отмененный документ
            if (documentToDelete.State == OutboundDocumentState.Shipped || documentToDelete.State == OutboundDocumentState.Canceled)
            {
                throw new InvalidOperationException($"Cannot delete outbound document with ID {id} in state {documentToDelete.State}.");
            }

            await _outboundDocumentRepository.DeleteAsync(id);
        }

        public async Task<OutboundResourceDto> AddOutboundResourceAsync(int documentId, OutboundResourceDto outboundResourceDto)
        {
            var document = await _outboundDocumentRepository.GetByIdAsync(documentId);
            if (document == null)
            {
                throw new ArgumentException($"Outbound Document with ID {documentId} not found.");
            }

            // Бизнес-логика: нельзя добавлять позиции в документ, который не в статусе "Новый"
            if (document.State != OutboundDocumentState.New)
            {
                throw new InvalidOperationException($"Cannot add resources to outbound document with ID {documentId} in state {document.State}.");
            }

            // Проверка существования Resource и UnitOfMeasure для позиции
            var resourceExists = await _resourceRepository.GetByIdAsync(outboundResourceDto.ResourceId);
            if (resourceExists == null)
            {
                throw new ArgumentException($"Resource with ID {outboundResourceDto.ResourceId} not found.");
            }

            var unitExists = await _unitOfMeasureRepository.GetByIdAsync(outboundResourceDto.UnitOfMeasureId);
            if (unitExists == null)
            {
                throw new ArgumentException($"UnitOfMeasure with ID {outboundResourceDto.UnitOfMeasureId} not found.");
            }

            // Проверка наличия достаточного количества товара
            var balance = await _balanceService.GetBalanceByResourceAndUnitAsync(outboundResourceDto.ResourceId, outboundResourceDto.UnitOfMeasureId);
            if (balance == null || balance.Quantity < outboundResourceDto.Quantity)
            {
                throw new InvalidOperationException($"Insufficient stock for Resource ID {outboundResourceDto.ResourceId} and Unit ID {outboundResourceDto.UnitOfMeasureId}. Available: {balance?.Quantity ?? 0}.");
            }

            var outboundResourceEntity = _mapper.Map<OutboundResource>(outboundResourceDto);
            outboundResourceEntity.OutboundDocumentId = documentId; // Убеждаемся, что ID документа установлен
            var createdOutboundResource = await _outboundResourceRepository.AddAsync(outboundResourceEntity);
            return _mapper.Map<OutboundResourceDto>(createdOutboundResource);
        }

        public async Task UpdateOutboundResourceAsync(int documentId, int outboundResourceId, OutboundResourceDto outboundResourceDto)
        {
            var document = await _outboundDocumentRepository.GetByIdAsync(documentId);
            if (document == null)
            {
                throw new ArgumentException($"Outbound Document with ID {documentId} not found.");
            }

            // Бизнес-логика: нельзя изменять позиции в документе, который не в статусе "Новый"
            if (document.State != OutboundDocumentState.New)
            {
                throw new InvalidOperationException($"Cannot update resources in outbound document with ID {documentId} in state {document.State}.");
            }

            var existingOutboundResource = await _outboundResourceRepository.GetByIdAsync(outboundResourceId);
            if (existingOutboundResource == null || existingOutboundResource.OutboundDocumentId != documentId)
            {
                throw new ArgumentException($"Outbound Resource with ID {outboundResourceId} not found for document ID {documentId}.");
            }

            // Проверка наличия достаточного количества товара (если количество увеличивается)
            if (outboundResourceDto.Quantity > existingOutboundResource.Quantity)
            {
                var quantityDifference = outboundResourceDto.Quantity - existingOutboundResource.Quantity;
                var balance = await _balanceService.GetBalanceByResourceAndUnitAsync(outboundResourceDto.ResourceId, outboundResourceDto.UnitOfMeasureId);
                if (balance == null || balance.Quantity < quantityDifference)
                {
                    throw new InvalidOperationException($"Insufficient stock for Resource ID {outboundResourceDto.ResourceId} and Unit ID {outboundResourceDto.UnitOfMeasureId}. Available: {balance?.Quantity ?? 0}.");
                }
            }

            _mapper.Map(outboundResourceDto, existingOutboundResource);
            await _outboundResourceRepository.UpdateAsync(existingOutboundResource);
        }

        public async Task DeleteOutboundResourceAsync(int documentId, int outboundResourceId)
        {
            var document = await _outboundDocumentRepository.GetByIdAsync(documentId);
            if (document == null)
            {
                throw new ArgumentException($"Outbound Document with ID {documentId} not found.");
            }

            // Бизнес-логика: нельзя удалять позиции из документа, который не в статусе "Новый"
            if (document.State != OutboundDocumentState.New)
            {
                throw new InvalidOperationException($"Cannot delete resources from outbound document with ID {documentId} in state {document.State}.");
            }

            var outboundResourceToDelete = await _outboundResourceRepository.GetByIdAsync(outboundResourceId);
            if (outboundResourceToDelete == null || outboundResourceToDelete.OutboundDocumentId != documentId)
            {
                throw new ArgumentException($"Outbound Resource with ID {outboundResourceId} not found for document ID {documentId}.");
            }
            await _outboundResourceRepository.DeleteAsync(outboundResourceToDelete.Id);
        }

        // --- Метод проведения документа (отгрузки) ---
        public async Task ProcessOutboundDocumentAsync(int documentId)
        {
            var document = await _outboundDocumentRepository.GetByIdAsync(documentId);
            if (document == null)
            {
                throw new ArgumentException($"Outbound Document with ID {documentId} not found.");
            }

            if (document.State == OutboundDocumentState.Shipped || document.State == OutboundDocumentState.Canceled)
            {
                throw new InvalidOperationException($"Outbound Document with ID {documentId} is already shipped or canceled.");
            }

            // Начинаем транзакцию
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                // Загружаем все позиции документа
                var outboundResources = await _dbContext.OutboundResources
                    .Where(or => or.OutboundDocumentId == documentId)
                    .ToListAsync();

                if (!outboundResources.Any())
                {
                    throw new InvalidOperationException($"Outbound Document with ID {documentId} has no resources to process.");
                }

                foreach (var resource in outboundResources)
                {
                    // Используем BalanceService для вычитания количества
                    await _balanceService.SubtractQuantityFromBalanceAsync(resource.ResourceId, resource.UnitOfMeasureId, resource.Quantity);
                }

                // Устанавливаем статус документа как "Отгружен"
                document.State = OutboundDocumentState.Shipped;
                await _outboundDocumentRepository.UpdateAsync(document);

                await transaction.CommitAsync(); // Подтверждаем транзакцию
            }
            catch (Exception)
            {
                await transaction.RollbackAsync(); // Откатываем транзакцию в случае ошибки
                throw; // Перебрасываем исключение дальше
            }
        }
    }
}