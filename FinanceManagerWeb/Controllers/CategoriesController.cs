using Microsoft.AspNetCore.Mvc;
using FinanceManagerWeb.Models.Entities;
using FinanceManagerWeb.Repositories;
using System.Threading.Tasks;

namespace FinanceManagerWeb.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly ICategoryRepository _repository;

        public CategoriesController(ICategoryRepository repository)
        {
            _repository = repository;
        }

        // === ПЕРЕГЛЯД (Список категорій) ===
        public async Task<IActionResult> Index()
        {
            var categories = await _repository.GetAllAsync();
            return View(categories);
        }

        // === СТВОРЕННЯ (GET) - Показує форму ===
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // === СТВОРЕННЯ (POST) - Зберігає нову категорію (з типом!) ===
        [HttpPost]
        public async Task<IActionResult> Create(string name, string type)
        {
            if (!string.IsNullOrEmpty(name))
            {
                var newCategory = new Category 
                { 
                    Name = name, 
                    // Якщо тип раптом не передали, за замовчуванням ставимо Витрату
                    Type = string.IsNullOrEmpty(type) ? "Expense" : type 
                };
                
                await _repository.AddAsync(newCategory);
            }
            return RedirectToAction(nameof(Index));
        }

        // === РЕДАГУВАННЯ (GET) - Показує форму зі старими даними ===
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        // === РЕДАГУВАННЯ (POST) - Зберігає зміни ===
        [HttpPost]
        public async Task<IActionResult> Edit(int id, string name, string type)
        {
            var category = await _repository.GetByIdAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(name))
            {
                // Оновлюємо назву і тип
                category.Name = name;
                category.Type = type ?? "Expense";
                
                await _repository.UpdateAsync(category);
            }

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