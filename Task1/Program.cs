using System;

class Program
{
    static void Main(string[] args)
    {
        
        BankAccount myAcc = new BankAccount("ACC12345", 5000);

        Console.WriteLine("Account Number: " + myAcc.AccountNumber);

        myAcc.Deposit(2000);

        myAcc.Withdraw(1000);

        Console.WriteLine("Remaining Balance: " + myAcc.Balance);
    }
}
