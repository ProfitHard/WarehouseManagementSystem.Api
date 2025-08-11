using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Repositories
{
    public class OutboundResourceRepository : IOutboundResourceRepository
    {
        private readonly ApplicationDbContext _context;

        public OutboundResourceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OutboundResource?> GetByIdAsync(int id)
        {
            return await _context.OutboundResources.FindAsync(id);
        }

        public async Task<List<OutboundResource>> GetAllAsync()
        {
            return await _context.OutboundResources.ToListAsync();
        }

        public async Task<OutboundResource> AddAsync(OutboundResource outboundResource)
        {
            _context.OutboundResources.Add(outboundResource);
            await _context.SaveChangesAsync();
            return outboundResource;
        }

        public async Task UpdateAsync(OutboundResource outboundResource)
        {
            _context.Entry(outboundResource).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var outboundResource = await _context.OutboundResources.FindAsync(id);
            if (outboundResource != null)
            {
                _context.OutboundResources.Remove(outboundResource);
                await _context.SaveChangesAsync();
            }
        }
    }
}