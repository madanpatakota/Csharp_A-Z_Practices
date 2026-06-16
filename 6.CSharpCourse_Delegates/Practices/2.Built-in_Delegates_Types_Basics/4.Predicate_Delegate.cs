// PredicateExample.cs
using System;
using System.Collections.Generic;

namespace PredicateDelegateNamespace
{
    class Program
    {
        /*
         * Normal method to filter numbers based on a condition
         * Predicate: Represents a delegate that defines a method that takes one input parameter and returns a Boolean value.
        */

        static void FilterEvenNumbers(List<int> numbers)
        {

            Predicate<string> result_1 = (str) => str == "Csharp"; 

            bool istrue_1 = result_1("cSharp");
            Console.WriteLine(istrue_1);


            // Define a Predicate to filter even numbers

            //Here predicate is boolean return type . so whatever number%2 is true those records will be
            //captured.

            // I am writing for one core logic here . so if any one called this method it will check
            // number is even or not 

            Predicate<int> result_2 = (number) => number % 2 == 0;

            bool istrue_2 = result_2(20);
            Console.WriteLine(istrue_2);


            // Use the Predicate to filter even numbers
            List<int> evenNumbers = FilterNumbers(numbers, result_2);

            // Displaying the original and filtered even numbers
            Console.WriteLine("Original Numbers: " + string.Join(", ", numbers));
            Console.WriteLine("Even Numbers: " + string.Join(", ", evenNumbers));


            Console.ReadLine();

        }


        // Method to filter numbers based on a condition
        // here condition is a method type which represents predicate delegate method. 


        // Keep in mind condtion is taking input parameter and check that input is even or not.
        static List<int> FilterNumbers(List<int> numbers, Predicate<int> condition)
        {
            List<int> filteredNumbers = new List<int>();

            // Iterate through the list and apply the predicate
            foreach (var number in numbers)
            {

                //if (true)
                //{
                //   statements;
                //}

                if (condition(number))
                {
                    filteredNumbers.Add(number);
                }
            }

            return filteredNumbers;
        }

        static void Main()
        {
            // Sample list of numbers for testing
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };


            //Call the method to filter even numbers
            FilterEvenNumbers(numbers);

        }
    }
}
