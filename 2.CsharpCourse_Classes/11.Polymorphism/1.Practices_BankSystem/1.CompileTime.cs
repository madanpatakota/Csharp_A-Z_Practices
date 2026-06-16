using System;

#region About Polymorphism 

/*
Polymorphism in object-oriented programming allows objects of different classes to be treated as instances of a common superclass or interface, enabling flexibility and extensibility in code design.

There are two main types of polymorphism: compile - time polymorphism(static binding) and run-time polymorphism (dynamic binding).

Compile - time polymorphism occurs when the method to be invoked is determined at compile time, typically achieved through method overloading or operator overloading.

Run-time polymorphism occurs when the method to be invoked is determined at runtime, typically achieved through method overriding or interface implementation.
*/

#endregion

/*compile time polymorphism*/
namespace BankCompileTimePolymorphism
{
    class Bank
    {

        /*compile time polymorphism based on the location*/
        public void GetBranchDetails(string location)
        {
            Console.WriteLine($"Branch details for {location}");
        }

        public void GetBranchDetails(string location, string branchName)
        {
            Console.WriteLine($"Branch details for {location} - {branchName}");
        }

        public void GetBranchDetails(string location, string branchName, string branchCode)
        {
            Console.WriteLine($"Branch details for {location} - {branchName} - {branchCode}");
        }

        static void Main(string[] args) {
            Bank bank = new Bank();
            bank.GetBranchDetails("NewYork"); // Output: Branch details for NewYork
            bank.GetBranchDetails("NewYork", "Manhattan"); // Output: Branch details for NewYork - Manhattan
            bank.GetBranchDetails("NewYork", "Manhattan", "NY001"); // Output: Branch details for NewYork - Manhattan - NY001
        }
    }
}



#region Explanation
//
// This program demonstrates compile-time polymorphism in C# using method overloading.
// The Bank class has multiple overloaded methods named GetBranchDetails, which provide
// different levels of branch information based on the number of parameters passed.
// The Main method creates an instance of the Bank class and calls each overloaded method to display branch details.
// The method to be invoked is determined at compile time based on the number and type of arguments passed to the method.
// The output shows the branch details for different locations, branch names, and branch codes.

#endregion

