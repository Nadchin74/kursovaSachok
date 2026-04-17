using System;
using FinanceManagerWeb.Models.Entities;

namespace FinanceManagerWeb.Models.Entities
{
    public abstract class Transaction
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;

        // Робимо зв'язки необов'язковими (nullable), щоб уникнути помилок Foreign Key
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        public int? WalletId { get; set; }
        public Wallet? Wallet { get; set; }
    }
}