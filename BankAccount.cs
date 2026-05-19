public class BankAccount
{
    private string accountHolderName;
    private decimal accountBalance;

    public BankAccount(string name, decimal balance)
    {
        accountHolderName = name;
        accountBalance = balance;
    }

    public void Deposit(decimal amount)
    {
        accountBalance = accountBalance + amount;
        Console.WriteLine("Deposited " + amount);
    }

    public void Withdraw(decimal amount)
    {
        if (amount > accountBalance)
        {
            Console.WriteLine("Insufficient Balance");
        }
        else
        {
            accountBalance = accountBalance - amount;
            Console.WriteLine("Withdrawn " + amount);
        }
    }

    public decimal GetBalance()
    {
        return accountBalance;
    }
}
