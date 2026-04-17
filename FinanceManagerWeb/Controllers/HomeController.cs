using Microsoft.AspNetCore.Mvc;
using FinanceManagerWeb.Models;
using FinanceManagerWeb.Repositories;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using FinanceManagerWeb.Models.Entities;

namespace FinanceManagerWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ITransactionRepository _transactionRepository;

        // Підключаємо репозиторій транзакцій до Головного контролера
        public HomeController(ITransactionRepository transactionRepository)
        {
            _transactionRepository = transactionRepository;
        }

        public async Task<IActionResult> Index()
        {
            // Отримуємо всі транзакції
            var transactions = await _transactionRepository.GetAllAsync();

            // Рахуємо статистику
            var totalIncome = transactions.Where(t => t is Income).Sum(t => t.Amount);
            var totalExpense = transactions.Where(t => t is Expense).Sum(t => t.Amount);
            var balance = totalIncome - totalExpense;

            // Передаємо дані на сторінку через ViewBag
            ViewBag.TotalIncome = totalIncome;
            ViewBag.TotalExpense = totalExpense;
            ViewBag.Balance = balance;

            // Беремо лише 5 найновіших транзакцій для швидкого перегляду
            var recentTransactions = transactions.Take(5).ToList();

            return View(recentTransactions);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}