using FinanceManagerWeb.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FinanceManagerWeb.Repositories
{
    public interface ICategoryRepository
    {
        // Отримати всі категорії
        Task<IEnumerable<Category>> GetAllAsync();
        
        // Знайти категорію за ID (для редагування)
        // Знак питання (?) означає, що може повернути null, якщо не знайде (щоб не було жовтих попереджень)
        Task<Category?> GetByIdAsync(int id);
        
        // Додати нову
        Task AddAsync(Category category);
        
        // Оновити існуючу (зберегти зміни)
        Task UpdateAsync(Category category);
        
        // Видалити за ID
        Task DeleteAsync(int id);
    }
}