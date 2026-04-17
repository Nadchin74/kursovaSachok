using Microsoft.AspNetCore.Mvc;
using FinanceManagerWeb.Models.Entities;
using FinanceManagerWeb.Repositories;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace FinanceManagerWeb.Controllers
{
    public class PiggyBanksController : Controller
    {
        private readonly IPiggyBankRepository _repository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly ITransactionRepository _transactionRepo;

        public PiggyBanksController(
            IPiggyBankRepository repository, 
            ICategoryRepository categoryRepository,
            ITransactionRepository transactionRepo)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
            _transactionRepo = transactionRepo;
        }

        // === ПЕРЕГЛЯД (Список банок) ===
        public async Task<IActionResult> Index()
        {
            var banks = await _repository.GetAllAsync();
            return View(banks);
        }

        // === СТВОРЕННЯ (GET) - Форма створення ===
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            // Передаємо ВСІ категорії (і доходи, і витрати)
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View();
        }

        // === СТВОРЕННЯ (POST) - Зберігаємо в базу ===
        [HttpPost]
        public async Task<IActionResult> Create(string name, decimal goal, int[] selectedCategories)
        {
            var piggyBank = new PiggyBank
            {
                Name = string.IsNullOrWhiteSpace(name) ? "Моя Банка" : name,
                Goal = goal,
                Balance = 0,
                // Перетворюємо масив вибраних ID (наприклад [1, 3]) у рядок "1,3" для бази
                TriggerCategoryIds = selectedCategories != null ? string.Join(",", selectedCategories) : ""
            };

            await _repository.AddAsync(piggyBank);
            return RedirectToAction(nameof(Index));
        }

        // === ПОПОВНЕННЯ БАНКИ ===
        [HttpGet]
        public async Task<IActionResult> TopUp(int id)
        {
            var bank = await _repository.GetByIdAsync(id);
            if (bank == null) return NotFound();
            return View(bank);
        }

        [HttpPost]
        public async Task<IActionResult> TopUp(int id, decimal amount)
        {
            var bank = await _repository.GetByIdAsync(id);
            if (bank != null && amount > 0)
            {
                // Додаємо гроші в банку
                bank.Balance += amount;
                await _repository.UpdateAsync(bank);

                // Списуємо з основного балансу (робимо Витрату)
                var expense = new Expense
                {
                    Amount = amount,
                    Description = $"🐷 Ручне поповнення скарбнички: '{bank.Name}'",
                    Date = DateTime.Now,
                    CategoryId = null
                };
                await _transactionRepo.AddAsync(expense);
            }
            return RedirectToAction(nameof(Index));
        }

        // === ЗНЯТТЯ З БАНКИ ===
        [HttpGet]
        public async Task<IActionResult> Withdraw(int id)
        {
            var bank = await _repository.GetByIdAsync(id);
            if (bank == null) return NotFound();
            return View(bank);
        }

        [HttpPost]
        public async Task<IActionResult> Withdraw(int id, decimal amount)
        {
            var bank = await _repository.GetByIdAsync(id);
            // Перевіряємо, чи є така банка, сума більше 0 і чи не знімаємо більше, ніж там є
            if (bank != null && amount > 0 && amount <= bank.Balance)
            {
                // Забираємо гроші з банки
                bank.Balance -= amount;
                await _repository.UpdateAsync(bank);

                // Повертаємо на основний баланс (робимо Дохід)
                var income = new Income
                {
                    Amount = amount,
                    Description = $"🐷 Зняття зі скарбнички: '{bank.Name}'",
                    Date = DateTime.Now,
                    CategoryId = null
                };
                await _transactionRepo.AddAsync(income);
            }
            return RedirectToAction(nameof(Index));
        }
        // === ВИДАЛЕННЯ БАНКИ (Розбити банку) ===
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var bank = await _repository.GetByIdAsync(id);
            if (bank != null)
            {
                // Якщо в банці були гроші, повертаємо їх на основний баланс!
                if (bank.Balance > 0)
                {
                    var income = new Income
                    {
                        Amount = bank.Balance,
                        Description = $"🐷 Розбито скарбничку: '{bank.Name}' (Повернення коштів)",
                        Date = DateTime.Now,
                        CategoryId = null
                    };
                    await _transactionRepo.AddAsync(income);
                }

                // Видаляємо саму банку з бази даних
                await _repository.DeleteAsync(id);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}