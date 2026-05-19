public class Program
{
    public static void Main(String[] args)
    {
        Console.WriteLine("Enter your name\n");
        string owner = Console.ReadLine();

        Console.WriteLine("Enter your initial deposit\n");
        decimal money = Convert.ToDecimal(Console.ReadLine());

        BankAccount account = new BankAccount(owner, money);

        while (true)
        {
            Console.WriteLine("Bank Menu Choose required option\n");
            Console.WriteLine("1 - Deposit");
            Console.WriteLine("2 - Withdraw");
            Console.WriteLine("3 - Check Balance");
            Console.WriteLine("4 - Exit");
            Console.WriteLine("Enter your choice\n");

            int choice = Convert.ToInt32(Console.ReadLine());

            if (choice == 4)
            {
                Console.WriteLine("Thanks for using service\n");
                break;
            }
            else if (choice == 1)
            {
                Console.WriteLine("Enter depositing amount\n");
                decimal depositAmount = Convert.ToDecimal(Console.ReadLine());
                account.Deposit(depositAmount);
            }
            else if (choice == 2)
            {
                Console.WriteLine("Enter withdrawing amount\n");
                decimal withdrawAmount = Convert.ToDecimal(Console.ReadLine());
                account.Withdraw(withdrawAmount);
            }
            else if (choice == 3)
            {
                Console.WriteLine("Current balance: " + account.GetBalance());
            }
        }
    }
}
