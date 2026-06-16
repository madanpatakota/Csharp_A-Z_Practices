using System;
using System.Collections.Generic;

namespace Practices
{
    internal class ListExample
    {
        static void Main()
        {
            /* 1. Dynmaic Re-size
             * Explanation: The list automatically resizes as you add or remove elements.
             */

            List<int> numbers = new List<int>();

            // Adding elements
            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);
            Console.WriteLine($"Size of numbers {numbers.Count}");

            Console.WriteLine("List Elements:");
            foreach (int num in numbers)
            {
                Console.WriteLine(num);
            }

            // Removing an element
            numbers.Remove(20);
            Console.WriteLine($"Size of numbers After Removing 20 {numbers.Count}");

            Console.WriteLine("\nAfter Removing 20:");
            foreach (int num in numbers)
            {
                Console.WriteLine(num);
            }


            /*2.TypeSafety
             * Explanation: The list ensures that only elements of the specified type are added.
             */

            List<string> names = new List<string> { "Alice", "Bob", "Charlie" };

            // Adding another string
            names.Add("David");

            Console.WriteLine("List of Names:");
            foreach (string name in names)
            {
                Console.WriteLine(name);
            }

            // Uncommenting the line below would cause a compile-time error
            // names.Add(100); // Error: Cannot add an int to a List<string>


            /*3. Built-in Methods
             * Explanation: The List class provides many useful methods for working with lists.
             */

            List<int> scores = new List<int> { 10, 20, 30, 40 };

            Console.WriteLine("Original List:");
            foreach (int num in scores)
            {
                Console.WriteLine(num);
            }

            // Inserting a value at a specific index
            scores.Insert(2, 25);
            Console.WriteLine("\nAfter Inserting 25 at index 2:");
            foreach (int num in scores)
            {
                Console.WriteLine(num);
            }


            // Removing an element at a specific index
            scores.RemoveAt(1);
            Console.WriteLine("\nAfter Removing element at index 1:");
            foreach (int num in scores)
            {
                Console.WriteLine($"\nNumber : {num} ....");
            }

            // updating an element at a specific index
            scores[2] = 35;
            Console.WriteLine("\nAfter Updating element at index 2:");
            foreach (int num in scores)
            {
                Console.WriteLine(num);
            }


            // Checking if the list contains a value
            bool contains20 = scores.Contains(20);
            Console.WriteLine($"\nDoes the list contain 20? {contains20}");






        }
    }
}
