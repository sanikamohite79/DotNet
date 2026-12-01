namespace Banking;
public class AccountHandler
{
    public void PayIncomeTax(object? sender, EventArgs e)
    {
        Console.WriteLine("Paying incometax for the account");
    }

    public void BlockAccount(object? sender, EventArgs e)
    {
        Console.WriteLine("Account is blocked");
    }
}