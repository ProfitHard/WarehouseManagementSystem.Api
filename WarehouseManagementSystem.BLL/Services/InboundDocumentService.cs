using AutoMapper;
using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Dal; // Для ApplicationDbContext и транзакций
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Bll.Services
{
    public class InboundDocumentService : IInboundDocumentService
    {
        private readonly IInboundDocumentRepository _inboundDocumentRepository;
        private readonly IInboundResourceRepository _inboundResourceRepository;
        private readonly IBalanceService _balanceService;
        private readonly IResourceRepository _resourceRepository;
        private readonly IUnitOfMeasureRepository _unitOfMeasureRepository;
        private readonly IMapper _mapper;
        private readonly ApplicationDbContext _dbContext; // Для ручного управления транзакциями

        public InboundDocumentService(
            IInboundDocumentRepository inboundDocumentRepository,
            IInboundResourceRepository inboundResourceRepository,
            IBalanceService balanceService,
            IResourceRepository resourceRepository,
            IUnitOfMeasureRepository unitOfMeasureRepository,
            IMapper mapper,
            ApplicationDbContext dbContext)
        {
            _inboundDocumentRepository = inboundDocumentRepository;
            _inboundResourceRepository = inboundResourceRepository;
            _balanceService = balanceService;
            _resourceRepository = resourceRepository;
            _unitOfMeasureRepository = unitOfMeasureRepository;
            _mapper = mapper;
            _dbContext = dbContext;
        }

        public async Task<InboundDocumentDto?> GetInboundDocumentByIdAsync(int id)
        {
            var document = await _inboundDocumentRepository.GetByIdAsync(id);
            return _mapper.Map<InboundDocumentDto>(document);
        }

        public async Task<List<InboundDocumentDto>> GetAllInboundDocumentsAsync()
        {
            var documents = await _inboundDocumentRepository.GetAllAsync();
            return _mapper.Map<List<InboundDocumentDto>>(documents);
        }

        public async Task<InboundDocumentDto> CreateInboundDocumentAsync(InboundDocumentDto inboundDocumentDto)
        {
            // Бизнес-логика: проверка на уникальность номера документа, если это требуется

            // Устанавливаем статус "Новый" по умолчанию
            inboundDocumentDto.State = InboundDocumentState.New;

            var documentEntity = _mapper.Map<InboundDocument>(inboundDocumentDto);
            var createdDocument = await _inboundDocumentRepository.AddAsync(documentEntity);
            return _mapper.Map<InboundDocumentDto>(createdDocument);
        }

        public async Task UpdateInboundDocumentAsync(int id, InboundDocumentDto inboundDocumentDto)
        {
            var existingDocument = await _inboundDocumentRepository.GetByIdAsync(id);
            if (existingDocument == null)
            {
                throw new ArgumentException($"Inbound Document with ID {id} not found.");
            }

            // Бизнес-логика: можно запретить изменение документа после проведения
            if (existingDocument.State == InboundDocumentState.Processed)
            {
                throw new InvalidOperationException($"Cannot update processed Inbound Document with ID {id}.");
            }

            _mapper.Map(inboundDocumentDto, existingDocument);
            await _inboundDocumentRepository.UpdateAsync(existingDocument);
        }

        public async Task DeleteInboundDocumentAsync(int id)
        {
            var documentToDelete = await _inboundDocumentRepository.GetByIdAsync(id);
            if (documentToDelete == null)
            {
                throw new ArgumentException($"Inbound Document with ID {id} not found.");
            }

            // Бизнес-логика: можно запретить удаление проведенного документа или требовать отмены проведения
            if (documentToDelete.State == InboundDocumentState.Processed)
            {
                throw new InvalidOperationException($"Cannot delete processed Inbound Document with ID {id}.  Cancel it first.");
            }

            await _inboundDocumentRepository.DeleteAsync(id);
        }

        public async Task<InboundResourceDto> AddInboundResourceAsync(int documentId, InboundResourceDto inboundResourceDto)
        {
            var document = await _inboundDocumentRepository.GetByIdAsync(documentId);
            if (document == null)
            {
                throw new ArgumentException($"Inbound Document with ID {documentId} not found.");
            }

            // Бизнес-логика: нельзя добавлять позиции в проведенный документ
            if (document.State == InboundDocumentState.Processed)
            {
                throw new InvalidOperationException($"Cannot add resources to processed Inbound Document with ID {documentId}.");
            }

            // Проверка существования Resource и UnitOfMeasure для позиции
            var resourceExists = await _resourceRepository.GetByIdAsync(inboundResourceDto.ResourceId);
            if (resourceExists == null)
            {
                throw new ArgumentException($"Resource with ID {inboundResourceDto.ResourceId} not found.");
            }

            var unitExists = await _unitOfMeasureRepository.GetByIdAsync(inboundResourceDto.UnitOfMeasureId);
            if (unitExists == null)
            {
                throw new ArgumentException($"UnitOfMeasure with ID {inboundResourceDto.UnitOfMeasureId} not found.");
            }

            var inboundResourceEntity = _mapper.Map<InboundResource>(inboundResourceDto);
            inboundResourceEntity.InboundDocumentId = documentId; // Убеждаемся, что ID документа установлен
            var createdInboundResource = await _inboundResourceRepository.AddAsync(inboundResourceEntity);
            return _mapper.Map<InboundResourceDto>(createdInboundResource);
        }

        public async Task UpdateInboundResourceAsync(int documentId, int inboundResourceId, InboundResourceDto inboundResourceDto)
        {
            var document = await _inboundDocumentRepository.GetByIdAsync(documentId);
            if (document == null)
            {
                throw new ArgumentException($"Inbound Document with ID {documentId} not found.");
            }

            // Бизнес-логика: нельзя изменять позиции в проведенном документе
            if (document.State == InboundDocumentState.Processed)
            {
                throw new InvalidOperationException($"Cannot update resources in processed Inbound Document with ID {documentId}.");
            }

            var existingInboundResource = await _inboundResourceRepository.GetByIdAsync(inboundResourceId);
            if (existingInboundResource == null || existingInboundResource.InboundDocumentId != documentId)
            {
                throw new ArgumentException($"Inbound Resource with ID {inboundResourceId} not found for document ID {documentId}.");
            }
            // Проверки на ResourceId/UnitOfMeasureId и Quantity, как в CreateInboundResourceAsync

            _mapper.Map(inboundResourceDto, existingInboundResource);
            await _inboundResourceRepository.UpdateAsync(existingInboundResource);
        }

        public async Task DeleteInboundResourceAsync(int documentId, int inboundResourceId)
        {
            var document = await _inboundDocumentRepository.GetByIdAsync(documentId);
            if (document == null)
            {
                throw new ArgumentException($"Inbound Document with ID {documentId} not found.");
            }

            // Бизнес-логика: нельзя удалять позиции из проведенного документа
            if (document.State == InboundDocumentState.Processed)
            {
                throw new InvalidOperationException($"Cannot delete resources from processed Inbound Document with ID {documentId}.");
            }

            var inboundResourceToDelete = await _inboundResourceRepository.GetByIdAsync(inboundResourceId);
            if (inboundResourceToDelete == null || inboundResourceToDelete.InboundDocumentId != documentId)
            {
                throw new ArgumentException($"Inbound Resource with ID {inboundResourceId} not found for document ID {documentId}.");
            }
            await _inboundResourceRepository.DeleteAsync(inboundResourceToDelete.Id);
        }

        // --- Метод проведения документа ---
        public async Task ProcessInboundDocumentAsync(int documentId)
        {
            var document = await _inboundDocumentRepository.GetByIdAsync(documentId);
            if (document == null)
            {
                throw new ArgumentException($"Inbound Document with ID {documentId} not found.");
            }

            if (document.State == InboundDocumentState.Processed)
            {
                throw new InvalidOperationException($"Inbound Document with ID {documentId} is already processed.");
            }

            // Начинаем транзакцию, чтобы гарантировать атомарность
            using var transaction = await _dbContext.Database.BeginTransactionAsync();
            try
            {
                // Загружаем все позиции документа
                var inboundResources = await _dbContext.InboundResources
                    .Where(ir => ir.InboundDocumentId == documentId)
                    .ToListAsync();

                if (!inboundResources.Any())
                {
                    throw new InvalidOperationException($"Inbound Document with ID {documentId} has no resources to process.");
                }

                foreach (var resource in inboundResources)
                {
                    // Используем BalanceService для добавления количества
                    await _balanceService.AddQuantityToBalanceAsync(resource.ResourceId, resource.UnitOfMeasureId, resource.Quantity);
                }

                // Устанавливаем статус документа как проведенный
                document.State = InboundDocumentState.Processed;
                await _inboundDocumentRepository.UpdateAsync(document); // Обновить статус документа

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