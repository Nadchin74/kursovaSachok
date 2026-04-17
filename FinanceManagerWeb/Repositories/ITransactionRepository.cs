using FinanceManagerWeb.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceManagerWeb.Repositories
{
    public interface ITransactionRepository
    {
        // Отримати всі транзакції
        Task<IEnumerable<Transaction>> GetAllAsync();
        
        // Знайти одну транзакцію за ID (для редагування)
        Task<Transaction?> GetByIdAsync(int id);
        
        // Додати нову
        Task AddAsync(Transaction transaction);
        
        // Оновити існуючу (зберегти зміни)
        Task UpdateAsync(Transaction transaction);
        
        // Видалити за ID
        Task DeleteAsync(int id);
    }
}