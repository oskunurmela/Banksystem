using System;
using System.Text.Json.Serialization;
using BankSystem.Exceptions;
using BankSystem.Interfaces;

namespace BankSystem.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "accountType")]
    [JsonDerivedType(typeof(CheckingAccount), "checking")]
    [JsonDerivedType(typeof(SavingsAccount), "savings")]
    [JsonDerivedType(typeof(InvestmentAccount), "investment")]
    public abstract class Account : IAccount
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string OwnerId { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Transaction> Transactions { get; set; } = new();

        public abstract string AccountTypeName { get; }

        private decimal _balance = 0;
        public decimal Balance
        {
            get => _balance;
            set
            {
                if (value < 0)
                    throw new InvalidAmountException(value);
                _balance = value;
            }
        }

        public static string[] GetAccountTypeNames()
        {
            return new string[] { "Käyttely­tili", "Säästötili", "Sijoitustili" };
        }

        public virtual bool Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidAmountException(amount);

            _balance += amount;
            Transactions.Add(new Transaction(TransactionType.Deposit, amount, _balance));
            return true;
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidAmountException(amount);
            if (amount > _balance)
                throw new InsufficientFundsException(_balance, amount);

            _balance -= amount;
            Transactions.Add(new Transaction(TransactionType.Withdrawal, amount, _balance));
            return true;
        }

        public override string ToString()
            => $"[{AccountTypeName}] {AccountNumber} | Saldo: {Balance:C2}";
    }
}
