using System;
using System.Linq;
using BankSystem.Exceptions;
using BankSystem.Models;
using BankSystem.Services;

Console.OutputEncoding = System.Text.Encoding.UTF8;

var bank = new BankService();
bool running = true;

Console.WriteLine("╔═════════════════════╗");
Console.WriteLine("║  PANKKIJÄRJESTELMÄ  ║");
Console.WriteLine("╚═════════════════════╝");

while (running)
{
    Console.WriteLine();
    Console.WriteLine("1  Luo uusi asiakas");
    Console.WriteLine("2  Listaa asiakkaat");
    Console.WriteLine("3  Avaa uusi tili");
    Console.WriteLine("4  Näytä tilit");
    Console.WriteLine("5  Talleta rahaa");
    Console.WriteLine("6  Nosta rahaa");
    Console.WriteLine("7  Siirrä rahaa");
    Console.WriteLine("8  Tapahtumahistoria");
    Console.WriteLine();
    Console.WriteLine("0  Lopeta");
    Console.Write("Valinta: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1": LuoAsiakas();      break;
        case "2": ListaaAsiakkaat(); break;
        case "3": AvaaTili();        break;
        case "4": NaytaTilit();      break;
        case "5": Talleta();         break;
        case "6": Nosta();           break;
        case "7": Siirra();          break;
        case "8": Historia();        break;
        case "0": running = false;   break;
        default: Console.WriteLine("Tuntematon valinta."); break;
    }
}

Console.WriteLine("Lopetetaan!");

void LuoAsiakas()
{
    try
    {
        string name  = Kysy("Nimi");
        string email = Kysy("Sähköposti");
        var c = bank.CreateCustomer(name, email);
        Console.WriteLine($"Asiakas luotu: {c}");
    }
    catch (BankException ex) { Console.WriteLine($"virhe {ex.Message}"); }
}

void ListaaAsiakkaat()
{
    var lista = bank.GetAllCustomers();
    if (lista.Count == 0) { Console.WriteLine("Ei asiakkaita."); return; }
    foreach (var c in lista) Console.WriteLine($"  {c}");
}

void AvaaTili()
{
    try
    {
        var asiakas = HaeAsiakas();

        string[] tyypit = Account.GetAccountTypeNames();
        Console.WriteLine("Tilityyppi:");
        for (int i = 0; i < tyypit.Length; i++)
            Console.WriteLine($"  {i + 1}  {tyypit[i]}");

        string valinta = Kysy("Valinta (1/2/3)");
        var tili = bank.CreateAccount(asiakas, valinta);
        Console.WriteLine($"Tili avattu: {tili}");
    }
    catch (BankException ex)  { Console.WriteLine($"virhe {ex.Message}"); }
    catch (ArgumentException ex) { Console.WriteLine($"virhe {ex.Message}"); }
}

void NaytaTilit()
{
    try
    {
        var asiakas = HaeAsiakas();
        var tilit = bank.GetAccountsByCustomer(asiakas);
        if (tilit.Count == 0) { Console.WriteLine("Ei tilejä."); return; }
        foreach (var t in tilit) Console.WriteLine($"  {t}");
    }
    catch (BankException ex) { Console.WriteLine($"virhe {ex.Message}"); }
}

void Talleta()
{
    try
    {
        var tili = HaeTili();
        decimal summa = KysyDesimaalit("Summa (€)");
        bank.Deposit(tili, summa);
        Console.WriteLine($"Talletettiin {summa:C2}. Uusi saldo: {tili.Balance:C2}");
    }
    catch (BankException ex) { Console.WriteLine($"virhe {ex.Message}"); }
}

void Nosta()
{
    try
    {
        var tili = HaeTili();
        decimal summa = KysyDesimaalit("Summa (€)");
        bank.Withdraw(tili, summa);
        Console.WriteLine($"Nostettiin {summa:C2}. Uusi saldo: {tili.Balance:C2}");
    }
    catch (InsufficientFundsException ex) { Console.WriteLine($"virhe {ex.Message}"); }
    catch (BankException ex)              { Console.WriteLine($"virhe {ex.Message}"); }
}

void Siirra()
{
    try
    {
        Console.WriteLine("Lähtötili:");
        var lahto = HaeTili();
        Console.WriteLine("Kohdetili:");
        var kohde = HaeTili();
        decimal summa = KysyDesimaalit("Summa (€)");
        bank.Transfer(lahto, kohde, summa);
        Console.WriteLine($"Siirretty {summa:C2}.");
    }
    catch (InsufficientFundsException ex) { Console.WriteLine($"virhe {ex.Message}"); }
    catch (BankException ex)              { Console.WriteLine($"virhe {ex.Message}"); }
}

void Historia()
{
    try
    {
        var tili = HaeTili();
        Console.WriteLine($"\n{tili}");
        if (tili.Transactions.Count == 0) { Console.WriteLine("Ei tapahtumia."); return; }
        foreach (var t in tili.Transactions.OrderByDescending(t => t.Timestamp))
            Console.WriteLine($"  {t}");
    }
    catch (BankException ex) { Console.WriteLine($"virhe {ex.Message}"); }
}


string Kysy(string label)
{
    Console.Write($"{label}: ");
    return Console.ReadLine()?.Trim() ?? "";
}

decimal KysyDesimaalit(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        string input = Console.ReadLine()?.Replace(',', '.') ?? "";
        if (decimal.TryParse(input, System.Globalization.NumberStyles.Any,
                             System.Globalization.CultureInfo.InvariantCulture, out decimal val) && val > 0)
            return val;
        Console.WriteLine("Virhe!! Syötä positiivinen numero.");
    }
}

Customer HaeAsiakas()
{
    string haku = Kysy("Asiakkaan nimi tai ID");
    return bank.FindCustomer(haku);
}

Account HaeTili()
{
    string numero = Kysy("Tilinumero");
    return bank.FindAccount(numero);
}
