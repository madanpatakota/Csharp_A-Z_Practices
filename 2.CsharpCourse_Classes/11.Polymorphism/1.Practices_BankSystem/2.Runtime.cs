using System;


#region About Polymorphism

/*
Polymorphism in object-oriented programming allows objects of different classes to be treated as instances of a common superclass or interface, enabling flexibility and extensibility in code design.

There are two main types of polymorphism: compile - time polymorphism(static binding) and run-time polymorphism (dynamic binding).

Compile - time polymorphism occurs when the method to be invoked is determined at compile time, typically achieved through method overloading or operator overloading.

Run-time polymorphism occurs when the method to be invoked is determined at runtime, typically achieved through method overriding or interface implementation.
*/

#endregion

namespace BankingSystem_RunTimePolyExample
{

    public class Account
    {
        public virtual void Withdraw(double amount)
        {
            Console.WriteLine("Amount withdrawn from the account.");
        }
    }

    public class SavingsAccount : Account
    {
        public override void Withdraw(double amount)            
        {
            Console.WriteLine("Amount withdrawn from savings account.");
        }
    }

    public class CurrentAccount : Account
    {
        public override void Withdraw(double amount)
        {
            Console.WriteLine("Amount withdrawn from current account.");
        }
    }

    static class Program
    {
        static void Main(string[] args)
        {
            Account account = new Account();
            account.Withdraw(100);

            Account savingsAccount = new SavingsAccount();
            Account currentAccount = new CurrentAccount();

            savingsAccount.Withdraw(1000); // Output: Amount withdrawn(Here withdraw method is deciding at runtime i.e. i am taking from SavingsAccount) from savings account.
            currentAccount.Withdraw(2000); // Output: Amount withdrawn(Here withdraw method is deciding at runtime
                                           // i.e. i am taking from CurrentAccount) from current account.
        }
    }

}

#region Explanation

/*
Scenario Explanation:

Base Class:
- Account is the base class with a virtual Withdraw method.

Derived Classes:
- SavingsAccount and CurrentAccount are derived classes that override the Withdraw method with specific implementations.

Run-time Polymorphism:
- When invoking the Withdraw method on an Account object, the appropriate implementation (either from SavingsAccount or CurrentAccount) is chosen based on the actual type of the object, demonstrating run-time polymorphism.

Interface Implementation:
- Interface method implementation also demonstrates runtime polymorphism.
*/

#endregion