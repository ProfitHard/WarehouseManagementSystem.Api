using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Repositories
{
    public class OutboundDocumentRepository : IOutboundDocumentRepository
    {
        private readonly ApplicationDbContext _context;

        public OutboundDocumentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OutboundDocument?> GetByIdAsync(int id)
        {
            return await _context.OutboundDocuments.FindAsync(id);
        }

        public async Task<List<OutboundDocument>> GetAllAsync()
        {
            return await _context.OutboundDocuments.ToListAsync();
        }

        public async Task<OutboundDocument> AddAsync(OutboundDocument outboundDocument)
        {
            _context.OutboundDocuments.Add(outboundDocument);
            await _context.SaveChangesAsync();
            return outboundDocument;
        }

        public async Task UpdateAsync(OutboundDocument outboundDocument)
        {
            _context.Entry(outboundDocument).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var outboundDocument = await _context.OutboundDocuments.FindAsync(id);
            if (outboundDocument != null)
            {
                _context.OutboundDocuments.Remove(outboundDocument);
                await _context.SaveChangesAsync();
            }
        }
    }
}