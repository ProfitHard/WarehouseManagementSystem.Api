using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Bll.Services
{
    public class InboundResourceService : IInboundResourceService
    {
        private readonly IInboundResourceRepository _inboundResourceRepository;

        public InboundResourceService(IInboundResourceRepository inboundResourceRepository)
        {
            _inboundResourceRepository = inboundResourceRepository;
        }

        public async Task<InboundResource?> GetInboundResourceByIdAsync(int id)
        {
            return await _inboundResourceRepository.GetByIdAsync(id);
        }

        public async Task<List<InboundResource>> GetAllInboundResourcesAsync()
        {
            return await _inboundResourceRepository.GetAllAsync();
        }

        public async Task<InboundResource> CreateInboundResourceAsync(InboundResource inboundResource)
        {
            // Add business logic here (e.g., validation)
            return await _inboundResourceRepository.AddAsync(inboundResource);
        }

        public async Task UpdateInboundResourceAsync(InboundResource inboundResource)
        {
            // Add business logic here (e.g., validation)
            await _inboundResourceRepository.UpdateAsync(inboundResource);
        }

        public async Task DeleteInboundResourceAsync(int id)
        {
            // Add business logic here (e.g., checking dependencies)
            await _inboundResourceRepository.DeleteAsync(id);
        }
    }
}