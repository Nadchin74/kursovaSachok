using Microsoft.AspNetCore.Mvc;
using FinanceManagerWeb.Models.Entities;
using FinanceManagerWeb.Repositories;
using FinanceManagerWeb.Services; // Підключаємо наші правила
using System.Threading.Tasks;
using System.Linq;
using System;
using System.Collections.Generic;

namespace FinanceManagerWeb.Controllers
{
    public class TransactionsController : Controller
    {
        private readonly ITransactionRepository _repository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IEnumerable<ISmartRule> _smartRules; // Список усіх підключених правил

        // === КОНСТРУКТОР ===
        public TransactionsController(
            ITransactionRepository repository, 
            ICategoryRepository categoryRepository, 
            IEnumerable<ISmartRule> smartRules)
        {
            _repository = repository;
            _categoryRepository = categoryRepository;
            _smartRules = smartRules;
        }

        // === ПЕРЕГЛЯД (Список транзакцій + Фільтрація) ===
        public async Task<IActionResult> Index(string searchString, string month, string type)
        {
            var transactions = await _repository.GetAllAsync();

            if (!string.IsNullOrEmpty(searchString))
            {
                transactions = transactions.Where(t => 
                    (t.Description != null && t.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)) ||
                    (t.Category != null && t.Category.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase))
                );
            }

            if (!string.IsNullOrEmpty(month))
            {
                if (DateTime.TryParse(month + "-01", out DateTime parsedDate))
                {
                    transactions = transactions.Where(t => t.Date.Year == parsedDate.Year && t.Date.Month == parsedDate.Month);
                }
            }

            if (!string.IsNullOrEmpty(type))
            {
                if (type == "Income") transactions = transactions.Where(t => t is Income);
                else if (type == "Expense") transactions = transactions.Where(t => t is Expense);
            }

            var filteredTransactions = transactions.OrderByDescending(t => t.Date).ToList();
            ViewBag.Balance = filteredTransactions.Sum(t => t is Income ? t.Amount : -t.Amount);

            return View(filteredTransactions); 
        }

        // === СТВОРЕННЯ (GET) - Показує форму ===
        [HttpGet]
        public async Task<IActionResult> Create(string type = "Expense")
        {
            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            ViewBag.DefaultType = type; 
            return View();
        }

        // === СТВОРЕННЯ (POST) - Зберігає транзакцію і запускає ПРАВИЛА ===
        [HttpPost]
        public async Task<IActionResult> Create(decimal amount, string description, int? categoryId, string transactionType)
        {
            Transaction newTransaction = transactionType == "Income" 
                ? new Income { Amount = amount } 
                : new Expense { Amount = amount };

            newTransaction.Description = description ?? "";
            newTransaction.Date = DateTime.Now;
            newTransaction.CategoryId = categoryId;

            // Важливо: Завантажуємо об'єкт категорії з бази, щоб правила могли прочитати її назву
            if (categoryId.HasValue)
            {
                newTransaction.Category = await _categoryRepository.GetByIdAsync(categoryId.Value);
            }

            // 1. Зберігаємо основну транзакцію, яку ввів користувач
            await _repository.AddAsync(newTransaction);

            // 2. МАГІЯ ООП: Проганяємо транзакцію через усі існуючі правила
            // Якщо правило знайде "Каву" чи "Алкоголь", воно самостійно створить ще одну транзакцію
            if (_smartRules != null && _smartRules.Any())
            {
                foreach (var rule in _smartRules)
                {
                    await rule.ExecuteAsync(newTransaction, _repository, _categoryRepository);
                }
            }

            return RedirectToAction(nameof(Index));
        }

        // === РЕДАГУВАННЯ (GET) ===
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var transaction = await _repository.GetByIdAsync(id);
            if (transaction == null) return NotFound();

            ViewBag.Categories = await _categoryRepository.GetAllAsync();
            return View(transaction);
        }

        // === РЕДАГУВАННЯ (POST) ===
        [HttpPost]
        public async Task<IActionResult> Edit(int id, decimal amount, string description, int? categoryId, DateTime date)
        {
            var transaction = await _repository.GetByIdAsync(id);
            if (transaction == null) return NotFound();

            transaction.Amount = amount;
            transaction.Description = description ?? "";
            transaction.CategoryId = categoryId;
            transaction.Date = date;

            await _repository.UpdateAsync(transaction);
            return RedirectToAction(nameof(Index));
        }

        // === ВИДАЛЕННЯ (POST) ===
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            await _repository.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}