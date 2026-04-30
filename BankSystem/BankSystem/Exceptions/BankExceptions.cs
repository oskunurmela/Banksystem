using System;

namespace BankSystem.Exceptions
{
    public class BankException : Exception
    {
        public BankException(string message) : base(message) { }
    }

    public class InsufficientFundsException : BankException
    {
        public decimal Balance { get; }
        public decimal Amount { get; }

        public InsufficientFundsException(decimal balance, decimal amount)
            : base($"Saldo ei riitä. Saldo: {balance:C2}, Yritit nostaa: {amount:C2}")
        {
            Balance = balance;
            Amount = amount;
        }
    }

    public class InvalidAmountException : BankException
    {
        public InvalidAmountException(decimal amount)
            : base($"Virheellinen summa: {amount:C2}. Summan täytyy olla positiivinen.") { }
    }

    public class NotFoundException : BankException
    {
        public NotFoundException(string entity, string search)
            : base($"{entity} ei löydy: '{search}'") { }
    }
}
