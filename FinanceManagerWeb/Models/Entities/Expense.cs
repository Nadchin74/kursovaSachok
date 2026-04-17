namespace FinanceManagerWeb.Models.Entities
{
    public class Expense : Transaction
    {
        // Специфічне поле тільки для витрат
        public bool IsEssential { get; set; } 
    }
}