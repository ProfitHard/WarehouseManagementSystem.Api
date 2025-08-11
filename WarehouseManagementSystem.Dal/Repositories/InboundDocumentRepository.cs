using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Repositories
{
    public class InboundDocumentRepository : IInboundDocumentRepository
    {
        private readonly ApplicationDbContext _context;

        public InboundDocumentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<InboundDocument?> GetByIdAsync(int id)
        {
            return await _context.InboundDocuments.FindAsync(id);
        }

        public async Task<List<InboundDocument>> GetAllAsync()
        {
            return await _context.InboundDocuments.ToListAsync();
        }

        public async Task<InboundDocument> AddAsync(InboundDocument inboundDocument)
        {
            _context.InboundDocuments.Add(inboundDocument);
            await _context.SaveChangesAsync();
            return inboundDocument;
        }

        public async Task UpdateAsync(InboundDocument inboundDocument)
        {
            _context.Entry(inboundDocument).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var inboundDocument = await _context.InboundDocuments.FindAsync(id);
            if (inboundDocument != null)
            {
                _context.InboundDocuments.Remove(inboundDocument);
                await _context.SaveChangesAsync();
            }
        }
    }
}