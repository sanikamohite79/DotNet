namespace Banking;

class Account
{
    public event EventHandler? overBalance;
    public event EventHandler? underBalance;
    private string _accountNumber;
    private decimal _balance;

    public Account(string accountNumber, decimal initialBalance)
    {
        _accountNumber = accountNumber;
        _balance = initialBalance;
    }
    public decimal Balance => _balance;
    public string AccountNumber => _accountNumber;

    public void Deposite(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }
        _balance = _balance + amount;
 
        if (amount >= 250000)
        {
            overBalance?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be greater than zero.");
        }
        _balance = _balance - amount;
        if (amount >= 10000)
        {
            underBalance?.Invoke(this, EventArgs.Empty);
        }

    }
}