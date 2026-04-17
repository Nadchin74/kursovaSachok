using FinanceManagerWeb.Data;
using FinanceManagerWeb.Models.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceManagerWeb.Repositories
{
    public class PiggyBankRepository : IPiggyBankRepository
    {
        private readonly ApplicationDbContext _context;

        public PiggyBankRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PiggyBank>> GetAllAsync() => await _context.PiggyBanks.ToListAsync();
        public async Task<PiggyBank?> GetByIdAsync(int id) => await _context.PiggyBanks.FindAsync(id);
        public async Task AddAsync(PiggyBank piggyBank) { _context.PiggyBanks.Add(piggyBank); await _context.SaveChangesAsync(); }
        public async Task UpdateAsync(PiggyBank piggyBank) { _context.PiggyBanks.Update(piggyBank); await _context.SaveChangesAsync(); }
        public async Task DeleteAsync(int id) { var pb = await _context.PiggyBanks.FindAsync(id); if (pb != null) { _context.PiggyBanks.Remove(pb); await _context.SaveChangesAsync(); } }
    }
}