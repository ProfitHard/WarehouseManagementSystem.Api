using AutoMapper;
using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;
using WarehouseManagementSystem.Models;

namespace WarehouseManagementSystem.Bll.Services
{
    public class UnitOfMeasureService : IUnitOfMeasureService
    {
        private readonly IUnitOfMeasureRepository _unitOfMeasureRepository;
        private readonly IMapper _mapper;

        public UnitOfMeasureService(IUnitOfMeasureRepository unitOfMeasureRepository, IMapper mapper)
        {
            _unitOfMeasureRepository = unitOfMeasureRepository;
            _mapper = mapper;
        }

        public async Task<UnitOfMeasureDto?> GetUnitOfMeasureByIdAsync(int id)
        {
            var unitOfMeasure = await _unitOfMeasureRepository.GetByIdAsync(id);
            return _mapper.Map<UnitOfMeasureDto>(unitOfMeasure);
        }

        public async Task<List<UnitOfMeasureDto>> GetAllUnitOfMeasuresAsync()
        {
            var unitOfMeasures = await _unitOfMeasureRepository.GetAllAsync();
            return _mapper.Map<List<UnitOfMeasureDto>>(unitOfMeasures);
        }

        public async Task<UnitOfMeasureDto> CreateUnitOfMeasureAsync(UnitOfMeasureDto unitOfMeasureDto)
        {
            var unitOfMeasureEntity = _mapper.Map<UnitOfMeasure>(unitOfMeasureDto);
            var createdUnitOfMeasure = await _unitOfMeasureRepository.AddAsync(unitOfMeasureEntity);
            return _mapper.Map<UnitOfMeasureDto>(createdUnitOfMeasure);
        }

        public async Task UpdateUnitOfMeasureAsync(int id, UnitOfMeasureDto unitOfMeasureDto)
        {
            var existingUnitOfMeasure = await _unitOfMeasureRepository.GetByIdAsync(id);
            if (existingUnitOfMeasure == null)
            {
                throw new ArgumentException($"UnitOfMeasure with id {id} not found");
            }
            _mapper.Map(unitOfMeasureDto, existingUnitOfMeasure);
            await _unitOfMeasureRepository.UpdateAsync(existingUnitOfMeasure);
        }

        public async Task DeleteUnitOfMeasureAsync(int id)
        {
            await _unitOfMeasureRepository.DeleteAsync(id);
        }
    }
}