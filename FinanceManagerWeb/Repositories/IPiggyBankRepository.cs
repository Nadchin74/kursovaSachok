using FinanceManagerWeb.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceManagerWeb.Repositories
{
    public interface IPiggyBankRepository
    {
        Task<IEnumerable<PiggyBank>> GetAllAsync();
        Task<PiggyBank?> GetByIdAsync(int id);
        Task AddAsync(PiggyBank piggyBank);
        Task UpdateAsync(PiggyBank piggyBank);
        Task DeleteAsync(int id);
    }
}