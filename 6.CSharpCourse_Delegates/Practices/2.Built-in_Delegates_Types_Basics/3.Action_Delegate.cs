// ActionExample.cs
using System;
using System.Collections.Generic;
using static FuncDelegateNampespace.Program;

/*
  Action : Represents a delegate that can point to a method that takes zero or more input parameters and does not return a value (void).
 */
namespace ActionDelegateNamespace
{
    class Program
    {
        // Normal method to perform a bank transaction and display a message
        static void PerformTransaction(double amount)
        {
            // Define an Action to display a bank transaction message
            Action<string> displayBankMessage = (message) =>
            {
                Console.WriteLine($"Bank Transaction: {message}");
            };

            // Assume some bank logic here, for simplicity just displaying a message
            displayBankMessage($"Transaction completed. Amount: {amount:C}");
        }

        // Normal method to congratulate an employee and display a message
        static void CongratulateEmployee(string employeeName)
        {
            // Define an Action to display an employee congratulatory message
            Action<string> displayEmployeeMessage = message =>
            {
                Console.WriteLine($"Employee Congratulation: {message}");
            };

            // Assume some employee congratulation logic here, for simplicity just displaying a message
            displayEmployeeMessage($"Congratulations, {employeeName}!");
        }

        static void Main()
        {

            Action action = () => { Console.WriteLine("Hello"); };

            Action action1 = () => Console.WriteLine("Hello");
            Action<string> action2 = (str) => Console.WriteLine($"Hello, {str}");
            Action<int, int> action3 = (x, y) => Console.WriteLine($"Sum: {x + y}");


            Action<string, int, double, string> action_1 = (string fname, int i, double d, string lname) =>
                {
                    Console.WriteLine($"First name is" , fname);
                    Console.WriteLine($"Age is {i}");
                    Console.WriteLine($"Salary is {d}");
                    Console.WriteLine($"Last name is {lname}");
                };
            action_1("john", 10, 10.5, "Mr");


            List<int> data = new List<int>() {  10 , 20 ,30 ,30 ,40};

            // i want to add every value with +1 addition . so

            data.ForEach((x) => x = x + 1);

            Console.WriteLine($"Now updated data is ", data);
            
            // Using Action to perform a bank transaction
            PerformTransaction(500.0);

            // Using Action to congratulate an employee
            CongratulateEmployee("John Doe");
        }
    }
}


#region Explanation 

//Explanation:
//==============

//The PerformTransaction and CongratulateEmployee methods define Action<string> delegates (displayBankMessage and displayEmployeeMessage, respectively) directly within the methods.

//Each Action is responsible for displaying messages related to bank transactions or employee congratulations.

//The Main method calls PerformTransaction and CongratulateEmployee without the need to pass additional Action parameters.

//This example demonstrates the use of the Action delegate to encapsulate actions related to different scenarios in a bank and employee context, and the actions are defined directly within each method.

#endregion
