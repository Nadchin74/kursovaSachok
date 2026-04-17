namespace FinanceManagerWeb.Models.Entities
{
    // Символ ":" означає наслідування (Income успадковує Transaction)
    public class Income : Transaction
    {
        // Специфічне поле тільки для доходу
        public string Source { get; set; } = string.Empty; 
    }
}