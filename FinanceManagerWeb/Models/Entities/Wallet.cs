namespace FinanceManagerWeb.Models.Entities
{
    public class Wallet
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public string Currency { get; set; } = "UAH";
        public int UserId { get; set; }
        public User? User { get; set; }
        public List<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}