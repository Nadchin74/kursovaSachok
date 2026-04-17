using FinanceManagerWeb.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinanceManagerWeb.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        // Основна таблиця транзакцій
        public DbSet<Transaction> Transactions { get; set; }
        
        // Додаємо ці два рядки, щоб база 100% побачила наших спадкоємців
        public DbSet<Income> Incomes { get; set; }   
        public DbSet<Expense> Expenses { get; set; } 
        
        public DbSet<Category> Categories { get; set; }
        public DbSet<PiggyBank> PiggyBanks { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Налаштування ООП (спадкування) для бази даних
            modelBuilder.Entity<Transaction>()
                .HasDiscriminator<string>("TransactionType")
                .HasValue<Income>("Income")
                .HasValue<Expense>("Expense");
        }
    }
}