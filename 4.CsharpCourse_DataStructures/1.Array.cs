using System;
using System.Collections.ObjectModel;

namespace CsharpCourse_DataStructures
{
    class ArrayExample
    {
        static void Main()
        {
            // here 
            FixedSizeArray();
            Console.ReadLine();
        }
        static void FixedSizeArray()
        {
            //An array is a fixed-size, ordered collection of elements of the same type.
            // Creating an integer array with Fixed size of 4
            int[] numbers = new int[4];

            numbers[0] = 10;
            numbers[1] = 20;
            numbers[2] = 30;
            numbers[3] = 40;


            //(or)
            //int[] numbers1 = { 10, 20, 30, 40 }; Here you are declaring and initializing the array in one line.
            //in 2 cases , the array will be created with the same size of 4 and the same elements.


            Console.WriteLine("The second element is: " + numbers[1]); // Accessing and printing the second element

            numbers[5] = 60;
            //System.IndexOutOfRangeException: 'Index was outside the bounds of the array.'

            //Console.WriteLine("The second element is: " + numbers); // Accessing and printing the second element


           

            //Add the 5 number to each elememt of the array
            foreach (int i in numbers)
            {
                {
                    numbers[i] = numbers[i] + 5; ;
                    //numbers[i] += 5;
                    Console.WriteLine(numbers[i]);
                }


                numbers[2] = 60; // Here directly assigned the integer value.
                int number2 = numbers[2];  // and numbers[2] which contains the integer assigned to number2

                

                //IndexOf is the method in Array class that is used to find the index of the specified element in the array.
                Array.IndexOf(numbers, 20); // 1   // Here we are searching for the index of the number 20 in the array
                Array.IndexOf(numbers, 50); // -1  // Here we are searching for the index of the number 50 in the array
                Array.IndexOf(numbers, 30); // 2   // Here we are searching for the index of the number 30 in the array

               


                //Remind the method overloading . Here Sort Expecting the upto 17 parameters
                //Sort is the method in Array class that is used to sort the elements of the array in ascending order.
                Array.Sort(numbers); // Sort the array in ascending order (10, 20, 30, 40)
                //Sort is the static method in Array for sort the your numbers


                // Create the Other array with the same size
                int[] destinationArray = new int[numbers.Length];

                // Copy the entire source array to the destination array
                Array.Copy(numbers, destinationArray, numbers.Length);

                // Display the copied values
                Console.WriteLine("Destination Array Elements:");
                foreach (int value in destinationArray)
                {
                    Console.WriteLine(value);
                }


                ReadOnlyCollection<int> numbers1 = Array.AsReadOnly(numbers);
                //numbers1[1] = 210;

            }
        }

    }
}

#region Arrays
/*Explanaiton about Arrays

Fixed Size: Arrays have a fixed length once declared and cannot be resized dynamically.
----------
Zero-Based Indexing: Arrays start indexing from 0, meaning the first element is accessed at index 0.
-----------------
Homogeneous Data: Arrays store elements of the same data type, ensuring consistency.
-----------------
Access Using Index: Array elements are accessed directly using their index for fast data retrieval.
-----------------
Default Values: When declared, arrays initialize their elements with default values(e.g., 0 for numbers, null for objects).
-----------------
 */
#endregion