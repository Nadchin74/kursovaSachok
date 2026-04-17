using System.ComponentModel.DataAnnotations;

namespace FinanceManagerWeb.Models.Entities
{
    public class PiggyBank
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // Наприклад: "На iPhone 15"

        public decimal Balance { get; set; } = 0; // Скільки вже є грошей

        public decimal Goal { get; set; } // Скільки хочемо зібрати (Ціль)

        // Тут ми будемо зберігати ID категорій, з яких треба знімати 10% 
        // Зберігатимемо просто як рядок: "1,5,8" (це найпростіший варіант для бази даних)
        public string TriggerCategoryIds { get; set; } = ""; 
    }
}