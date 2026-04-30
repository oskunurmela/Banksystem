using System;
using System.Linq;
using BankSystem.Exceptions;
using BankSystem.Models;

namespace BankSystem.Services
{
    public class BankService
    {
        private readonly BankData _data;
        private readonly FileHandler _fileHandler;

        public BankService()
        {
            _fileHandler = new FileHandler();
            _data = _fileHandler.Load();
        }

        public Customer CreateCustomer(string name, string email)
        {
            var customer = new Customer { Name = name, Email = email };
            _data.Customers.Add(customer);
            _fileHandler.Save(_data);
            return customer;
        }

        public List<Customer> GetAllCustomers() => _data.Customers;

        public Customer FindCustomer(string idOrName)
        {
            var customer = _data.Customers.FirstOrDefault(c =>
                c.Id.StartsWith(idOrName, StringComparison.OrdinalIgnoreCase) ||
                c.Name.Contains(idOrName, StringComparison.OrdinalIgnoreCase));

            if (customer is null)
                throw new NotFoundException("Asiakas", idOrName);

            return customer;
        }

        public Account CreateAccount(Customer customer, string valinta)
        {
            Account account = valinta switch
            {
                "1" => new CheckingAccount(),
                "2" => new SavingsAccount(),
                "3" => new InvestmentAccount(),
                _ => throw new ArgumentException("Valitse 1, 2 tai 3.")
            };

            account.OwnerId = customer.Id;
            account.AccountNumber = GenerateAccountNumber();

            _data.Accounts.Add(account);
            _fileHandler.Save(_data);
            return account;
        }

        public List<Account> GetAccountsByCustomer(Customer customer)
            => _data.Accounts.Where(a => a.OwnerId == customer.Id).ToList();

        public Account FindAccount(string accountNumber)
        {
            var account = _data.Accounts.FirstOrDefault(a =>
                a.AccountNumber.Equals(accountNumber, StringComparison.OrdinalIgnoreCase));

            if (account is null)
                throw new NotFoundException("Tili", accountNumber);

            return account;
        }

        public void Deposit(Account account, decimal amount)
        {
            account.Deposit(amount);
            _fileHandler.Save(_data);
        }

        public void Withdraw(Account account, decimal amount)
        {
            account.Withdraw(amount);
            _fileHandler.Save(_data);
        }

        public void Transfer(Account from, Account to, decimal amount)
        {
            from.Withdraw(amount);
            to.Deposit(amount);

            from.Transactions.Last().Note = $"→ {to.AccountNumber}";
            to.Transactions.Last().Note   = $"← {from.AccountNumber}";

            _fileHandler.Save(_data);
        }

        private string GenerateAccountNumber()
        {
            var rng = new Random();
            string digits = string.Concat(Enumerable.Range(0, 14).Select(_ => rng.Next(0, 10)));
            return $"FI{digits}";
        }
    }
}
