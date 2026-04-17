using FinanceManagerWeb.Models.Entities;
using FinanceManagerWeb.Repositories;
using System.Threading.Tasks;

namespace FinanceManagerWeb.Services
{
    // Інтерфейс для всіх розумних правил (Патерн Стратегія / Спостерігач)
    public interface ISmartRule
    {
        // Метод, який перевіряє транзакцію і, якщо треба, виконує магію
        Task ExecuteAsync(Transaction newTransaction, ITransactionRepository transactionRepo, ICategoryRepository categoryRepo);
    }
}