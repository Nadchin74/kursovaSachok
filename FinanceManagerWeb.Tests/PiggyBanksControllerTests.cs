using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using FinanceManagerWeb.Controllers;
using FinanceManagerWeb.Models.Entities;
using FinanceManagerWeb.Repositories;

namespace FinanceManagerWeb.Tests
{
    public class PiggyBanksControllerTests
    {
        [Fact]
        public async Task Index_ReturnsViewResult_WithListOfPiggyBanks()
        {
            // 1. Налаштування (Arrange)
            
            // Створюємо "заглушки" (Mocks) для всіх трьох репозиторіїв, які вимагає контролер
            var mockPiggyRepo = new Mock<IPiggyBankRepository>();
            var mockCategoryRepo = new Mock<ICategoryRepository>();
            var mockTransactionRepo = new Mock<ITransactionRepository>();

            // Налаштовуємо основний репозиторій, щоб він повертав список скарбничок
            mockPiggyRepo.Setup(repo => repo.GetAllAsync())
                .ReturnsAsync(new List<PiggyBank> 
                { 
                    new PiggyBank { Id = 1, Name = "Тестова Скарбничка 1", Balance = 100 },
                    new PiggyBank { Id = 2, Name = "Тестова Скарбничка 2", Balance = 200 }
                });

            // Передаємо ВСІ ТРИ об'єкти в конструктор контролера
            var controller = new PiggyBanksController(
                mockPiggyRepo.Object, 
                mockCategoryRepo.Object, 
                mockTransactionRepo.Object
            );

            // 2. Дія (Act)
            var result = await controller.Index();

            // 3. Перевірка (Assert)
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsAssignableFrom<IEnumerable<PiggyBank>>(viewResult.ViewData.Model);
            Assert.NotEmpty(model);
        }
    }
}