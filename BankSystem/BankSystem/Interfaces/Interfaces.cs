namespace BankSystem.Interfaces
{
    public interface IAccount
    {
        string AccountNumber { get; }
        string AccountTypeName { get; }
        decimal Balance { get; }
        bool Deposit(decimal amount);
        bool Withdraw(decimal amount);
    }

    public interface IFileHandler
    {
        void Save(BankSystem.Models.BankData data);
        BankSystem.Models.BankData Load();
    }
}
