using AutoMapper;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Bll.Services
{
    public class ResourceService : IResourceService
    {
        private readonly IResourceRepository _resourceRepository;
        private readonly IInboundResourceRepository _inboundResourceRepository; // Добавляем зависимость
        private readonly IOutboundResourceRepository _outboundResourceRepository; // Добавляем зависимость
        private readonly IMapper _mapper;

        public ResourceService(
            IResourceRepository resourceRepository,
            IInboundResourceRepository inboundResourceRepository,
            IOutboundResourceRepository outboundResourceRepository,
            IMapper mapper)
        {
            _resourceRepository = resourceRepository;
            _inboundResourceRepository = inboundResourceRepository;
            _outboundResourceRepository = outboundResourceRepository;
            _mapper = mapper;
        }

        public async Task<ResourceDto?> GetResourceByIdAsync(int id)
        {
            var resource = await _resourceRepository.GetByIdAsync(id);
            return _mapper.Map<ResourceDto>(resource); // Маппинг из Entity в DTO
        }

        public async Task<List<ResourceDto>> GetAllResourcesAsync()
        {
            var resources = await _resourceRepository.GetAllAsync();
            return _mapper.Map<List<ResourceDto>>(resources); // Маппинг из List<Entity> в List<DTO>
        }

        public async Task<ResourceDto> CreateResourceAsync(ResourceDto resourceDto)
        {
            // Бизнес-логика: проверка на уникальность имени
            var existingResource = await _resourceRepository.GetAllAsync();
            if (existingResource.Any(r => r.Name.ToLower() == resourceDto.Name.ToLower() && r.State == 0)) // Проверяем только активные ресурсы
            {
                throw new ArgumentException($"Ресурс с именем '{resourceDto.Name}' уже существует.");
            }

            var resourceEntity = _mapper.Map<Resource>(resourceDto); // Маппинг из DTO в Entity
            resourceEntity.State = 0; // Новый ресурс всегда активен по умолчанию (например, 0 - Активен)

            var createdResource = await _resourceRepository.AddAsync(resourceEntity);
            return _mapper.Map<ResourceDto>(createdResource); // Маппинг обратно в DTO
        }

        public async Task UpdateResourceAsync(int id, ResourceDto resourceDto)
        {
            var existingResource = await _resourceRepository.GetByIdAsync(id);
            if (existingResource == null)
            {
                throw new ArgumentException($"Ресурс с ID {id} не найден.");
            }

            // Бизнес-логика: проверка на уникальность имени, исключая текущий ресурс
            var existingResourceWithSameName = await _resourceRepository.GetAllAsync();
            if (existingResourceWithSameName.Any(r => r.Name.ToLower() == resourceDto.Name.ToLower() && r.Id != id && r.State == 0))
            {
                throw new ArgumentException($"Ресурс с именем '{resourceDto.Name}' уже существует.");
            }

            _mapper.Map(resourceDto, existingResource); // Маппинг обновленных данных из DTO в существующую Entity

            await _resourceRepository.UpdateAsync(existingResource);
        }

        public async Task ArchiveResourceAsync(int id) // Changed from Delete to Archive (Soft Delete)
        {
            var resourceToArchive = await _resourceRepository.GetByIdAsync(id);
            if (resourceToArchive == null)
            {
                throw new ArgumentException($"Ресурс с ID {id} не найден.");
            }

            // Бизнес-логика: проверка, используется ли ресурс в активных документах
            var inboundUsages = await _inboundResourceRepository.GetAllAsync();
            // Предполагаем, что InboundDocument.Date > DateTime.Now.AddYears(-1) означает "недавний"
            if (inboundUsages.Any(ir => ir.ResourceId == id && ir.InboundDocument.Date > DateTime.Now.AddYears(-1)))
            {
                throw new InvalidOperationException($"Ресурс с ID {id} не может быть архивирован, так как он используется в недавних документах поступления.");
            }

            var outboundUsages = await _outboundResourceRepository.GetAllAsync();
            // Проверка на незавершенные отгрузки
            // Используем OutboundDocumentState.Shipped, чтобы проверить, что документ НЕ отгружен (т.е. находится в состоянии New или InProcess)
            // Исправлено: проверка на состояния, отличные от "Отгружен" (Shipped)
            if (outboundUsages.Any(or => or.ResourceId == id && or.OutboundDocument.State != OutboundDocumentState.Shipped))
            {
                throw new InvalidOperationException($"Ресурс с ID {id} не может быть архивирован, так как он используется в незавершенных документах отгрузки.");
            }

            // Выполняем "мягкое" удаление (архивирование)
            resourceToArchive.State = 1; // Устанавливаем статус "Архивирован" (нужно определить Enum для State ресурса)
            await _resourceRepository.UpdateAsync(resourceToArchive);
        }
    }
}