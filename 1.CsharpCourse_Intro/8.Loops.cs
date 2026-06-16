using System;
using System.CodeDom.Compiler;

/// <summary>
/// 
/// Looping system.
/// Loops in C# are used to execute a block of code repeatedly as long as a specific condition is met to creteria
/// 
/// use f10 and f11 while debugging(Recommandation)
/// </summary>
class Loops
{
    static void Main()
    {

        /*
           The for loop is used when you know the number of iterations in advance.
           It has three parts: initialization(int i = 0), condition(i < 5), and iteration(i++).
           The loop executes while the condition is true.

          Keep in mind for loop:

           1   From where i have to start(means what is the initinal value)
           2.  What is the condition(means when i have to stop)
           3.  What is the increment or decrement value(means how many steps i have to take)


       */

        //1.for loop
        //     1              3                2
        //    initliztion     condition        Assignment
        for (int myCurrency = 1; myCurrency < 5; myCurrency = myCurrency + 1) //concentrate on the mycurrency remainingnothing update
        {
            Console.WriteLine(myCurrency + " Note");
            //number1 = number1 + 1;
        }
        //Here print even and odd number also by changing the condition



        Console.WriteLine("-----------------------------------------------------------------------");

        /* 
           The while loop is used when you want to repeat a block of code as long as a condition is true. 
           It evaluates the condition before each iteration.
        */
        //2. while Loop:
        int myIndianCurrency = 0; // Assume 0 rupees
        Console.WriteLine($"My Indian Currency is Before While Loop :  {myIndianCurrency}"); //

        while (myIndianCurrency < 5) // 
        {
            myIndianCurrency = myIndianCurrency + 1;   //Adding 1 rupee Coin to the Current currency
            Console.WriteLine($"My Indian Currency is Now {myIndianCurrency}"); //0
        }



        // i want to Calculate the sum of the value in the container.

        int[] currencyNotesBox = { 50, 100, 100, 100, 200 }; // Assume 100 notes are 3 in the box
        //Console.WriteLine($"My Indian Currency is Before While Loop :  {myIndianCurrency}"); //

        int countingStage = 0;
        int TotalAmount = 0;

        while (countingStage < currencyNotesBox.Length) // 
        {
            Console.WriteLine(
                $"Counting state is {countingStage} , " +
                $" Currency Note is {currencyNotesBox[countingStage]}," +
                $" Before Counting Total Amount is : {TotalAmount} " );

            TotalAmount = TotalAmount + currencyNotesBox[countingStage]; //Add the current note value to TotalAmount
            countingStage = countingStage + 1;   //Please update the value while left the block
                                                 //otherwise always countstage always '0' only 

            Console.WriteLine($"Counting state is {countingStage} : After Counting Total Amount is : {TotalAmount}");
        }



        //Pick only 100 notes 
        while (countingStage < currencyNotesBox.Length)
        {
            if (currencyNotesBox[countingStage] == 100) // while pick the note i am checking weather note is 100 or not.
            {
                TotalAmount = TotalAmount + currencyNotesBox[countingStage]; //Add the current note value to TotalAmount
                Console.WriteLine($"Counting state is {countingStage} : Total Amount is : {TotalAmount}");
            }
            countingStage = countingStage + 1;   //Please update the value while left the block
                                                 //otherwise always countstage always '0' only 
        }


        //Pick not equals to 100 notes 
        while (countingStage < currencyNotesBox.Length)
        {
            if (currencyNotesBox[countingStage] != 100) // PIcking non 100 notes.
            {
                TotalAmount = TotalAmount + currencyNotesBox[countingStage]; //Add the current note value to TotalAmount
                Console.WriteLine($"Counting state is {countingStage} : Total Amount is : {TotalAmount}");
            }
            countingStage = countingStage + 1;   //Please update the value while left the block
                                                 //otherwise always countstage always '0' only 
        }


        Console.WriteLine("----------------------------------------------------------------------");

        /*
         * do-while Loop
           The do -while loop is similar to the while loop but guarantees that the block of code is executed at least once, 
           even if the condition is false initially.It checks the condition at the end of each iteration.
        */
        /*
           The do-while loop is used when you want to repeat a block of code 
           at least once and then continue as long as a condition is true.
        */

        // 1. Simple do-while Loop Example
        //int myIndianCurrency = 0; // Assume 0 rupees
        //Console.WriteLine($"My Indian Currency is Before Do-While Loop: {myIndianCurrency}");

        do
        {
            myIndianCurrency = myIndianCurrency + 1; // Adding 1 rupee Coin to the Current currency
            Console.WriteLine($"My Indian Currency is Now {myIndianCurrency}");
        } while (myIndianCurrency < 5);

        // 2. Counting Total Amount in the Box
        //int[] currencyNotesBox = { 50, 100, 100, 100, 200 }; // Assume 100 notes are 3 in the box
        //int countingStage = 0;
        //int TotalAmount = 0;

        Console.WriteLine("\nCounting Total Amount:");
        do
        {
            TotalAmount = TotalAmount + currencyNotesBox[countingStage]; // Add note value
            countingStage = countingStage + 1; // Move to next note

            Console.WriteLine($"Counting state is {countingStage} : Total Amount is : {TotalAmount}");
        } while (countingStage < currencyNotesBox.Length);

        // 3. Pick only 100 notes
        countingStage = 0;
        TotalAmount = 0; // Reset TotalAmount

        Console.WriteLine("\nPicking only 100 notes:");
        do
        {
            if (currencyNotesBox[countingStage] == 100) // Check if note is 100
            {
                TotalAmount = TotalAmount + currencyNotesBox[countingStage]; // Add value
                Console.WriteLine($"Counting state is {countingStage} : Total Amount is : {TotalAmount}");
            }
            countingStage = countingStage + 1; // Move to next note
        } while (countingStage < currencyNotesBox.Length);

        // 4. Pick notes NOT equal to 100
        countingStage = 0;
        TotalAmount = 0; // Reset TotalAmount

        Console.WriteLine("\nPicking notes not equal to 100:");
        do
        {
            if (currencyNotesBox[countingStage] != 100) // Picking non-100 notes
            {
                TotalAmount = TotalAmount + currencyNotesBox[countingStage]; // Add value
                Console.WriteLine($"Counting state is {countingStage} : Total Amount is : {TotalAmount}");
            }
            countingStage = countingStage + 1; // Move to next note
        } while (countingStage < currencyNotesBox.Length);

        Console.WriteLine("----------------------------------------------------------------------");



        /*
         * foreach Loop
         *  The foreach loop is used to iterate over elements in a collection (e.g., arrays, lists). 
         *  It automatically iterates through all the elements without needing an index or condition or assignment
         *  Real time enviornment we will follow this syntax..
         */

        int[] numbers = { 1, 2, 3, 4, 5 };
        foreach (int num in numbers)
        {
            Console.WriteLine(num);
        }


        string[] CurrencyNames = { "US Dollar", "Indian Rupee", "Kuwaiti Dinar" };
        foreach (string currencyName in CurrencyNames)
        {
            Console.WriteLine(currencyName + "Printed");
        }


        Console.ReadLine();

    }
}
