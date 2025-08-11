using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Repositories
{
    public class UnitOfMeasureRepository : IUnitOfMeasureRepository
    {
        private readonly ApplicationDbContext _context;

        public UnitOfMeasureRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UnitOfMeasure?> GetByIdAsync(int id)
        {
            return await _context.UnitOfMeasures.FindAsync(id);
        }

        public async Task<List<UnitOfMeasure>> GetAllAsync()
        {
            return await _context.UnitOfMeasures.ToListAsync();
        }

        public async Task<UnitOfMeasure> AddAsync(UnitOfMeasure unitOfMeasure)
        {
            _context.UnitOfMeasures.Add(unitOfMeasure);
            await _context.SaveChangesAsync();
            return unitOfMeasure;
        }

        public async Task UpdateAsync(UnitOfMeasure unitOfMeasure)
        {
            _context.Entry(unitOfMeasure).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var unitOfMeasure = await _context.UnitOfMeasures.FindAsync(id);
            if (unitOfMeasure != null)
            {
                _context.UnitOfMeasures.Remove(unitOfMeasure);
                await _context.SaveChangesAsync();
            }
        }
    }
}