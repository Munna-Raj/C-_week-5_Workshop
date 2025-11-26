public class BankAccount
{
    private string accountNumber;
    private double balance;

    
    public BankAccount(string accNumber, double initialBalance)
    {
        accountNumber = accNumber;

        
        if (initialBalance > 0)
            balance = initialBalance;
        else
            balance = 0;
    }

   
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
        }
    }

  
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance = Balance + amount;
            Console.WriteLine($"Deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than 0.");
        }
    }

  
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance = Balance - amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
        else
        {
            Console.WriteLine("Invalid withdraw amount.");
        }
    }
}
