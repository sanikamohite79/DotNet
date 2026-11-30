using Banking;

class Program
{
    static void Main(string[] args)
    {
       
        Account acc123 = new Account("1234", 10000);
        AccountHandler handler = new AccountHandler();
        acc123.overBalance += handler.PayIncomeTax;
        acc123.Deposite(500000);
        Console.WriteLine($"Account Number: {acc123.AccountNumber}");
        Console.WriteLine($"Account Balance: {acc123.Balance}");
        

        Console.WriteLine();


        Account acc = new Account("1234", 1000);
        AccountHandler handlers = new AccountHandler();
        acc.underBalance += handlers.BlockAccount;
        acc.Withdraw(50000);
        Console.WriteLine($"Account Number: {acc.AccountNumber}");
        Console.WriteLine($"Account Balance: {acc.Balance}");




    }
}