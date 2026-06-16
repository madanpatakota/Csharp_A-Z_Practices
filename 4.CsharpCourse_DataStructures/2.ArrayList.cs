using System;
using System.Collections;


namespace CsharpCourse_DataStructures
{
    class ArrayListExample
    {
        static void Main()
        {
            ArrayList numbers = new ArrayList();

            //1.Adding elements dynamically
            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);

            Console.WriteLine($"Size of numbers {numbers.Count}");

            Console.WriteLine("ArrayList after adding elements:");
            foreach (int num in numbers)
            {
                Console.WriteLine(num);
            }


            //2.Non-Generic Collection
            //Adding elements dynamically
            ArrayList items = new ArrayList();

            // Adding different data types
            items.Add(10);          // Integer
            items.Add("Hello");     // String
            items.Add(15.5);        // Double


            Console.WriteLine("ArrayList Elements:");
            foreach (var item in items)
            {
                Console.WriteLine($"{item} - ({item.GetType()})");
            }
            
            //3. Boxing and Unboxing
            /*
             * Explanation:
                    When storing value types (e.g., int) in an ArrayList, boxing occurs because the value type is converted to an object. 
            When accessingit, unboxing happens, converting it back to the value type. This can cause performance overhead.
             * 
             */

            ArrayList list = new ArrayList();

            // Boxing: Value types are converted to objects
            list.Add(10); // int is boxed to object
            list.Add(20);

            Console.WriteLine("Accessing values with unboxing:");
            // Unboxing: Convert back to int
            int firstValue = (int)list[0];
            int secondValue = (int)list[1];

            Console.WriteLine($"First Value: {firstValue}");
            Console.WriteLine($"Second Value: {secondValue}");



            /* 4.Internally Array-Based
             * An ArrayList uses an internal array to store its elements. When the capacity is exceeded, it automatically resizes by creating a new, larger array and copying the existing elements into it.
             */

            ArrayList numbers1 = new ArrayList(3); // Initial capacity of 3

            Console.WriteLine($"Initial Capacity: {numbers.Capacity}");

            // Adding more elements than the initial capacity
            numbers1.Add(10);
            numbers1.Add(20);
            numbers1.Add(30); 
            numbers1.Add(40);  // Capacity will be double automatically when you create the more than the your intical capacity

            

            Console.WriteLine("ArrayList Elements:");
            foreach (int num in numbers1)
            {
                Console.WriteLine(num);
            }


           
            
        }
    }
        


}
