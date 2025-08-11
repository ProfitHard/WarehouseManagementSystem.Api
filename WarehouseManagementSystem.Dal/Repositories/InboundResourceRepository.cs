using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Repositories
{
    public class InboundResourceRepository : IInboundResourceRepository
    {
        private readonly ApplicationDbContext _context;

        public InboundResourceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<InboundResource?> GetByIdAsync(int id)
        {
            return await _context.InboundResources.FindAsync(id);
        }

        public async Task<List<InboundResource>> GetAllAsync()
        {
            return await _context.InboundResources.ToListAsync();
        }

        public async Task<InboundResource> AddAsync(InboundResource inboundResource)
        {
            _context.InboundResources.Add(inboundResource);
            await _context.SaveChangesAsync();
            return inboundResource;
        }

        public async Task UpdateAsync(InboundResource inboundResource)
        {
            _context.Entry(inboundResource).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var inboundResource = await _context.InboundResources.FindAsync(id);
            if (inboundResource != null)
            {
                _context.InboundResources.Remove(inboundResource);
                await _context.SaveChangesAsync();
            }
        }
    }
}