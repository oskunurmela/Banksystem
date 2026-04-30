namespace BankSystem.Models
{
    public class CheckingAccount : Account
    {
        public override string AccountTypeName => "Käyttely­tili";
    }

    public class SavingsAccount : Account
    {
        public override string AccountTypeName => "Säästötili";
    }

    public class InvestmentAccount : Account
    {
        public override string AccountTypeName => "Sijoitustili";
    }
}
