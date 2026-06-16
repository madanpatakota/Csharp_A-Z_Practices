using System;

/*
 * 
An Exception is an unexpected issue that occurs in a program, preventing it from executing as intended. It can happen due to coding mistakes, system failures, or invalid user inputs, requiring correction to proceed


   Types of Exceptions: Exceptions in C# can be of various types, such as System.Exception, System.ArgumentException, System.NullReferenceException, etc. Each exception type represents a specific kind of error that may occur during program execution.

   Try-Catch Blocks: Exception handling in C# is typically done using try-catch blocks. The try block contains the code that may throw an exception, and the catch block handles the exception if one occurs.

  Syntax :
    try
    {
        // Code that may throw an exception
    }
    catch (Exception ex)
    {
        // Handle the exception
        Console.WriteLine($"An error occurred: {ex.Message}");
    }
    finally{
     
    }

 */

namespace ExceptionHandling2
{
    internal class Program
    {

        static void firstmethod()
        {

            try
            {
                string str = null;
                int length = str.Length; // This line will throw a NullReferenceException
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine("NullReferenceException occurred: " + ex.Message);
            }
        }

        static void secondmethod()
        {
            try
            {
                int.Parse("abc"); // This line will throw an ArgumentException
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("ArgumentException occurred: " + ex.Message);
            }
        }

        static void thirdmethod()
        {
            try
            {
                int age = -1;
                if (age < 0)
                {
                    throw new ArgumentException("Age cannot be negative.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("ArgumentException occurred: " + ex.Message);
            }
        }

        static void fourmethod()
        {
            try
            {
                int age = -1;
                if (age < 0)
                {
                    throw new ArgumentException("Age cannot be negative.");
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("ArgumentException occurred: " + ex.Message);
            }
        }

        static void fivemethod()
        {

            try
            {
                int[] numbers = { 1, 2, 3 };
                Console.WriteLine("Enter the index of the number you want to retrieve:");
                int index = int.Parse(Console.ReadLine());

                int result = numbers[index]; // This line may throw an IndexOutOfRangeException
                Console.WriteLine($"Number at index {index}: {result}");
            }
            catch (FormatException ex)
            {
                Console.WriteLine("FormatException occurred: " + ex.Message);
            }
            catch (IndexOutOfRangeException ex)
            {

                Console.WriteLine("IndexOutOfRangeException occurred: " + ex.Message);
            }
            catch (Exception ex)
            #region About Exception
            // In C#, the Exception class is the base class for all exceptions. It is defined in the System namespace. The Exception class provides properties and methods that allow developers to access information about the exception, such as its message, stack trace, inner exception, and more.
            // cannot i get details from argument exception  indexof range or format exception like that ?
            // Yes, absolutely! In C#, you can access detailed information about specific exceptions, such as ArgumentException, IndexOutOfRangeException, FormatException, and others. These exceptions are derived from the Exception class, which means they inherit all the properties and methods provided by the Exception class, and they may also add their own properties and methods specific to the type of exception.


            //The Exception class is used as the base class for all exception types in C#. Developers can create custom exception classes by deriving from the Exception class or one of its derived classes, such as ArgumentException, IOException, NullReferenceException, etc. Custom exception classes can provide additional properties and methods specific to the type of exception being thrown.
            #endregion
            {
                Console.WriteLine("An unexpected error occurred: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("The program has completed execution.");
            }
        }

        static void Main(string[] args)
        {

            firstmethod();
            secondmethod();
            thirdmethod();
            fourmethod();
            fivemethod();
            Console.ReadLine();

        }
    }
}
