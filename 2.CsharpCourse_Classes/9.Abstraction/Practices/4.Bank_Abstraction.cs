using System;

namespace BankAbstraction
{
    // Abstract class representing a generic Bank Account
    public abstract class BankAccount
    {
        public string AccountHolder { get; set; }
        public double Balance { get; protected set; } // Read-only outside the class

        // Abstract methods (essential features exposed)
        public abstract void Deposit(double amount);
        public abstract void Withdraw(double amount);
        public abstract void DisplayBalance();
    }

    // Concrete class implementing the BankAccount
    public class SavingsAccount : BankAccount
    {
        // Constructor to initialize account holder and balance
        public SavingsAccount(string accountHolder, double initialBalance)
        {
            AccountHolder = accountHolder;
            Balance = initialBalance;
        }

        // Implement the Deposit method
        public override void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Deposited {amount}. New Balance: {Balance}");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount.");
            }
        }

        // Implement the Withdraw method
        public override void Withdraw(double amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Withdrew {amount}. New Balance: {Balance}");
            }
            else
            {
                Console.WriteLine("Invalid or insufficient balance for withdrawal.");
            }
        }

        // Implement the DisplayBalance method
        public override void DisplayBalance()
        {
            Console.WriteLine($"Account Holder: {AccountHolder}, Balance: {Balance}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Create a SavingsAccount object
            BankAccount myAccount = new SavingsAccount("John Doe", 5000);

            // Perform basic banking operations
            myAccount.DisplayBalance(); // Output: Account Holder: John Doe, Balance: 5000
            myAccount.Deposit(2000);    // Output: Deposited 2000. New Balance: 7000
            myAccount.Withdraw(1500);   // Output: Withdrew 1500. New Balance: 5500
            myAccount.DisplayBalance(); // Output: Account Holder: John Doe, Balance: 5500
        }
    }
}

/*
    Explanation of Abstraction in the Program:
    ==========================================

    Abstract Class (BankAccount):
    -----------------------------
    Defines the essential features for any bank account:
        - Deposit(double amount)
        - Withdraw(double amount)
        - DisplayBalance()
    Hides the implementation details, leaving them to specific account types (like SavingsAccount).


    Concrete Class (SavingsAccount):
    --------------------------------
    Implements the abstract methods:
        - Logic for Deposit() (increases balance).
        - Logic for Withdraw() (validates amount and decreases balance).
        - Logic for DisplayBalance() (shows account details).

    Main Program:
    -------------
    The user interacts only with the abstract interface (the BankAccount class).
    The implementation details (how the balance is updated or validated) are hidden inside the SavingsAccount class.

    Key Takeaways:
    ==============
    What is Exposed (Essential Features):
        - Deposit(double amount)
        - Withdraw(double amount)
        - DisplayBalance()

    What is Hidden (Complexity):
        - How the balance is internally updated.
        - How withdrawal and deposit validations work.
        - How account details are stored and managed.

    This is abstraction, where the user focuses only on the essential features of the banking system and is shielded from the underlying implementation.
 */