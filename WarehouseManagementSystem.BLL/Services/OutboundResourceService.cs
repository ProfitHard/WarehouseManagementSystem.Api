using WarehouseManagementSystem.Bll.Interfaces;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Bll.Services
{
    public class OutboundResourceService : IOutboundResourceService
    {
        private readonly IOutboundResourceRepository _outboundResourceRepository;

        public OutboundResourceService(IOutboundResourceRepository outboundResourceRepository)
        {
            _outboundResourceRepository = outboundResourceRepository;
        }

        public async Task<OutboundResource?> GetOutboundResourceByIdAsync(int id)
        {
            return await _outboundResourceRepository.GetByIdAsync(id);
        }

        public async Task<List<OutboundResource>> GetAllOutboundResourcesAsync()
        {
            return await _outboundResourceRepository.GetAllAsync();
        }

        public async Task<OutboundResource> CreateOutboundResourceAsync(OutboundResource outboundResource)
        {
            // Add business logic here (e.g., validation)
            return await _outboundResourceRepository.AddAsync(outboundResource);
        }

        public async Task UpdateOutboundResourceAsync(OutboundResource outboundResource)
        {
            // Add business logic here (e.g., validation)
            await _outboundResourceRepository.UpdateAsync(outboundResource);
        }

        public async Task DeleteOutboundResourceAsync(int id)
        {
            // Add business logic here (e.g., checking dependencies)
            await _outboundResourceRepository.DeleteAsync(id);
        }
    }
}