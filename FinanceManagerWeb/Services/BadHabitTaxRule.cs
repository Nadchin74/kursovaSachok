using FinanceManagerWeb.Models.Entities;
using FinanceManagerWeb.Repositories;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace FinanceManagerWeb.Services
{
    public class BadHabitTaxRule : ISmartRule
    {
        private readonly IPiggyBankRepository _piggyBankRepo;

        // Впровадження залежностей (Dependency Injection)
        // Правило саме попросить систему дати йому доступ до таблиці Скарбничок
        public BadHabitTaxRule(IPiggyBankRepository piggyBankRepo)
        {
            _piggyBankRepo = piggyBankRepo;
        }

        public async Task ExecuteAsync(Transaction transaction, ITransactionRepository transactionRepo, ICategoryRepository categoryRepo)
        {
            // 1. Якщо транзакція не має категорії, нам ні з чим порівнювати — виходимо
            if (transaction.CategoryId == null) return;

            // 2. Захист від нескінченного циклу! 
            // Якщо це вже автоматичний переказ, ми ігноруємо його, щоб він не викликав сам себе знову і знову.
            if (transaction.Description != null && transaction.Description.StartsWith("🐷 Переказ у скарбничку")) return;

            // 3. Дістаємо всі скарбнички, які в нас є
            var allBanks = await _piggyBankRepo.GetAllAsync();

            foreach (var bank in allBanks)
            {
                // Якщо у банки не налаштовані категорії - пропускаємо її
                if (string.IsNullOrEmpty(bank.TriggerCategoryIds)) continue;

                // Перетворюємо рядок "1,3,5" у масив ідентифікаторів
                var triggerIds = bank.TriggerCategoryIds.Split(',');
                
                // 4. ПЕРЕВІРКА: Чи є ID категорії поточної транзакції у списку налаштувань цієї Банки?
                if (triggerIds.Contains(transaction.CategoryId.Value.ToString()))
                {
                    // ВИРАХОВУЄМО 10% від суми (і округлюємо до 2 знаків після коми)
                    decimal taxAmount = Math.Round(transaction.Amount * 0.10m, 2);

                    // КРОК А: Поповнюємо баланс самої Банки
                    bank.Balance += taxAmount;
                    await _piggyBankRepo.UpdateAsync(bank);

                    // КРОК Б: Створюємо системну транзакцію (Витрату), щоб ці 10% 
                    // реально списалися з твого основного гаманця (як у Монобанку!)
                    var autoTransfer = new Expense
                    {
                        Amount = taxAmount,
                        Description = $"🐷 Переказ у скарбничку: '{bank.Name}'",
                        Date = DateTime.Now,
                        CategoryId = null // Без категорії, щоб правило не спрацювало на неї
                    };

                    await transactionRepo.AddAsync(autoTransfer);
                }
            }
        }
    }
}