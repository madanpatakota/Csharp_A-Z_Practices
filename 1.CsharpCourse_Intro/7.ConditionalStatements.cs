using System;
using System.CodeDom.Compiler;
using System.Security.Policy;
/// <summary>
/// Conditional statements in C# allow you to control the flow of your program based on certain condition and expression(s). 
/// They enable you to execute specific code blocks if certain conditions are met. 
/// 
/// Set of statements executes based on the condition.
/// 

///if Statement:
///The if statement checks if the condition inside the parentheses is true. If the condition is true, the code block inside the curly braces {} is executed.

///if-else if Statement:
///The if-else if statement allows you to check multiple conditions in sequence. It executes the first code block where the condition is true and ignores the rest.

///if - else if - else Statement:
///The if - else if - else statement allows checking multiple conditions. It executes the first true condition. If none of the conditions are true, the else block executes by default.

/// </summary>
class ConditionalStatments
{
    static void Main()
    {

        //Block is nothing the code which is in the wrapper 

        /*1. If Statement:
            The if statement checks if the condition within the parentheses is true.If it is,
              the code block inside the curly braces is executed.

            In this example, if num is greater than 5, it prints the message.
        */
        if (10 > 5)
        {
            Console.WriteLine("10 is greater than 5.");
        }

        int Age = 30;

        //Console.WriteLine(num == 10);
        //Console.WriteLine(num > 10);
        //Console.WriteLine(num < 10);

        
        if (Age > 5)
        {
            Console.WriteLine("10 is greater than 5.");
        }


        if(Age > 5  && Age > 10)
        {
            Console.WriteLine("Age is Here greater than 5 and 3");
        }

        if (Age > 5 || Age > 3)
        {
            Console.WriteLine("Age is Here greater than 5 or greater than 3");
        }
       

        string employeeName = "John";

        if (employeeName == "John")
        {
            Console.WriteLine("John is working in Microsoft");
            Console.WriteLine("John is from UK");
            Console.WriteLine("John Age is 30");
        }



        Console.WriteLine("------------------------------------------------------------------");

        // About elseif
        //string customerName = "Ram";
        if (employeeName == "John")
        {
            Console.WriteLine("John is working in Microsoft");
            Console.WriteLine("John is from UK");
            Console.WriteLine("John Age is 30");
        }
        else if(employeeName == "Ram")
        {
            Console.WriteLine("Ram is working in Google");
            Console.WriteLine("Ram is from India");
            Console.WriteLine("Ram Age is 28");
        }
        else if (employeeName == "Lakshmi") // you can prepare multiple conditions
        {
            Console.WriteLine("Lakshmi is working in TCS");
            Console.WriteLine("Lakshmi is from India");
            Console.WriteLine("Lakshmi Age is 26");
        }



        int num3 = 3;
        if (num3 > 5)
        {
            Console.WriteLine("Number is greater than 5.");
        }
        else if (num3 == 5)
        {
            Console.WriteLine("Number is equal to 5.");
        }




        /*abuout else condition*/
        if (employeeName == "John")
        {
            Console.WriteLine("John is working in Microsoft");
            Console.WriteLine("John is from UK");
            Console.WriteLine("John Age is 30");
        }
        else if (employeeName == "Ram")
        {
            Console.WriteLine("Ram is working in Google");
            Console.WriteLine("Ram is from India");
            Console.WriteLine("Ram Age is 28");
        }
        else if (employeeName == "Lakshmi") // you can prepare multiple conditions
        {
            Console.WriteLine("Lakshmi is working in TCS");
            Console.WriteLine("Lakshmi is from India");
            Console.WriteLine("Lakshmi Age is 26");
        }
        else
        {
            Console.WriteLine("No employee found... Please check your input");
        }




        if (num3 > 5)
        {
            Console.WriteLine("Number is greater than 5.");
        }
        else if (num3 == 5)
        {
            Console.WriteLine("Number is equal to 5.");
        }
        else
        {
            Console.WriteLine("Number is not valid. please check with other number");
        }


        /*2.If - Else Statement:
           The if-else statement allows you to specify two code blocks: one to execute if the condition is true and another if the condition is false
        */
        int num2 = 3;
        if (num2 > 5)
        {
            Console.WriteLine("Number is greater than 5.");
        }
        else
        {
            Console.WriteLine("Number is not greater than 5.");
        }


        string bankName = "HDFC";
        int Amount = 10000;


        if(bankName == "HDFC" && Amount == 10000)
        {
            Console.WriteLine($"You are having {Amount}Rs in {bankName} ");
        }
        else
        {
            Console.WriteLine("Some thing is wrong. Please check after some time.");
        }



        Console.WriteLine   ("---------------------------------------------------------------");


        /*
        3.If - Else If - Else Statement:
        The if-else if-else statement allows you to test multiple conditions in sequence and execute the corresponding code block for the first condition that is true.
        */
        int num4 = 3;
        if (num4 > 5)
        {
            Console.WriteLine("Number is greater than 5.");
        }
        else if (num4 == 5)
        {
            Console.WriteLine("Number is equal to 5.");
        }
        else
        {
            Console.WriteLine("Number is less than 5.");
        }



        string designation = "SoftwareEngineer";

        if(designation == "Manager")
        {
            Console.WriteLine($"He/She is {designation}");
        }
        else if(designation == "SoftwareEngineer")
        {
            Console.WriteLine($"He/She is {designation}");
        }
        else
        {
            Console.WriteLine("He/She role is not available.");
        }


        Console.WriteLine("---------------------------------------------------------------");

        /*
        4.Switch Statement:
         The switch statement is used to evaluate a variable against multiple possible values (cases). It executes the code block associated with the matching case and break statement. If there's no match, the default case (if present) is executed.
        */

        int day = 1;
        string dayName;
        switch (day)
        {
            case 1:
                dayName = "Monday";
                break;
            case 2:
                dayName = "Tuesday";
                break;
            default:
                dayName = "Unknown";
                break;
        }
        Console.WriteLine(dayName);

        /*
          5.Ternary Operator:
           The ternary operator ? : is a concise way to perform a conditional operation. It evaluates the condition before the ?, and if it's true, it returns the expression before :; otherwise, it returns the expression after :.
        */

        int num4 = 7;
        string result = (num4 > 5) ? "Greater than 5" : "Not greater than 5";
        Console.WriteLine(result);

        Console.ReadLine();

    }
}
