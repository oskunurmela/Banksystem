using System;

namespace BankSystem.Models
{
    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Transfer
    }

    public class Transaction
    {
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal BalanceAfter { get; set; }
        public DateTime Timestamp { get; set; }
        public string? Note { get; set; }

        public Transaction() { }

        public Transaction(TransactionType type, decimal amount, decimal balanceAfter, string? note = null)
        {
            Type = type;
            Amount = amount;
            BalanceAfter = balanceAfter;
            Timestamp = DateTime.Now;
            Note = note;
        }

        public override string ToString()
        {
            string typeStr = Type switch
            {
                TransactionType.Deposit    => "Talletus  +",
                TransactionType.Withdrawal => "Nosto     -",
                TransactionType.Transfer   => "Siirto    ±",
                _ => "Tapahtuma"
            };
            string noteStr = Note is not null ? $"  ({Note})" : "";
            return $"{Timestamp:dd.MM.yyyy HH:mm}  {typeStr}{Amount,10:C2}  Saldo: {BalanceAfter:C2}{noteStr}";
        }
    }

    public class Customer
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public override string ToString() => $"{Name} ({Email}) | ID: {Id[..8]}";
    }
    public class BankData
    {
        public List<Customer> Customers { get; set; } = new();
        public List<Account> Accounts { get; set; } = new();
    }
}
