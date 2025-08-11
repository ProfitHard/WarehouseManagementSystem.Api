using Microsoft.EntityFrameworkCore;
using WarehouseManagementSystem.Dal.Interfaces;
using WarehouseManagementSystem.Dal.Models;

namespace WarehouseManagementSystem.Dal.Repositories
{
    public class BalanceRepository : IBalanceRepository
    {
        private readonly ApplicationDbContext _context;

        public BalanceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Balance?> GetByIdAsync(int id)
        {
            return await _context.Balances.FindAsync(id);
        }

        public async Task<List<Balance>> GetAllAsync()
        {
            return await _context.Balances.ToListAsync();
        }

        public async Task<Balance> AddAsync(Balance balance)
        {
            _context.Balances.Add(balance);
            await _context.SaveChangesAsync();
            return balance;
        }

        public async Task UpdateAsync(Balance balance)
        {
            _context.Entry(balance).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var balance = await _context.Balances.FindAsync(id);
            if (balance != null)
            {
                _context.Balances.Remove(balance);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<Balance?> GetBalanceByResourceAndUnitAsync(int resourceId, int unitId)
        {
            return await _context.Balances
                .FirstOrDefaultAsync(b => b.ResourceId == resourceId && b.UnitOfMeasureId == unitId);
        }
    }
}