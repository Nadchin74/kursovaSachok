using System.Collections.Generic;
using System.Threading.Tasks;
using Moq;
using Xunit;
using FinanceManagerWeb.Models.Entities;
using FinanceManagerWeb.Services;
using FinanceManagerWeb.Repositories;

namespace FinanceManagerWeb.Tests
{
    public class BadHabitTaxRuleTests
    {
        [Fact]
        public async Task ExecuteAsync_ShouldApply10PercentTax_WhenCategoryMatches()
        {
            // 1. Налаштування (Arrange)
            var piggyBankRepoMock = new Mock<IPiggyBankRepository>();
            var transactionRepoMock = new Mock<ITransactionRepository>(); // Додано Mock
            var categoryRepoMock = new Mock<ICategoryRepository>();       // Додано Mock
            
            var rule = new BadHabitTaxRule(piggyBankRepoMock.Object);

            var transaction = new Expense 
            { 
                Amount = 200, 
                CategoryId = 5, 
                Description = "Кава" 
            };

            var piggyBank = new PiggyBank 
            { 
                Id = 1, 
                TriggerCategoryIds = "5", 
                Balance = 0 
            };

            piggyBankRepoMock.Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<PiggyBank> { piggyBank });

            // 2. Дія (Act)
            // ПЕРЕДАЄМО ОБ'ЄКТИ ЗАМІСТЬ NULL
            await rule.ExecuteAsync(transaction, transactionRepoMock.Object, categoryRepoMock.Object);

            // 3. Перевірка (Assert)
            Assert.Equal(20, piggyBank.Balance);
            piggyBankRepoMock.Verify(r => r.UpdateAsync(piggyBank), Times.Once);
        }
    }
}