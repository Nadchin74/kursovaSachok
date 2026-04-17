using Xunit;
using FinanceManagerWeb.Models.Entities;

namespace FinanceManagerWeb.Tests
{
    public class ModelsTests
    {
        [Fact]
        public void PiggyBank_ShouldInitializeWithCorrectValues()
        {
            var piggyBank = new PiggyBank 
            { 
                Id = 1, 
                Name = "На відпустку", 
                Balance = 100.50m 
            };

            Assert.Equal(1, piggyBank.Id);
            Assert.Equal("На відпустку", piggyBank.Name);
            Assert.Equal(100.50m, piggyBank.Balance);
        }

        [Fact]
        public void Transaction_ShouldHaveRequiredProperties()
        {
            // Виправлено: використовуємо Expense замість абстрактного Transaction
            var transaction = new Expense 
            { 
                Id = 10, 
                Amount = 500, 
                Description = "Поповнення" 
            };

            Assert.Equal(10, transaction.Id);
            Assert.Equal(500, transaction.Amount);
            Assert.Equal("Поповнення", transaction.Description);
        }
    }
}