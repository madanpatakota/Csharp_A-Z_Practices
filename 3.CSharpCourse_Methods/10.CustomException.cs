using System;

// Define a custom exception
/// <summary>
/// Custom exception for invalid age values . Here we are inheriting the Exception class .
/// Exception class is a base class for all exceptions in C# and it is defined in the System namespace.
/// </summary>
class InvalidAgeException : Exception
{
    //public InvalidAgeException() : base("Age must be between 18 and 60.") { }

    public InvalidAgeException(string message) : base(message) { }

    //public InvalidAgeException(string message, Exception innerException)
    //    : base(message, innerException) { }
}

class Program
{
    public static void ValidateAge(int age)
    {
        if (age < 18 || age > 60)
        {
            throw new InvalidAgeException($"Invalid age: {age}. Age must be between 18 and 60.");
        }
        else
        {
            Console.WriteLine($"Age {age} is valid for this process.");
        }
    }

    static void Main()
    {
        try
        {
            Console.WriteLine("Enter your age:");
            int age = int.Parse(Console.ReadLine());

            ValidateAge(age); // Call the method to validate age
        }
        catch (InvalidAgeException ex)
        {
            Console.WriteLine($"Custom Exception Caught: {ex.Message}"); 
        }
        catch (Exception ex)
        {
            Console.WriteLine($"General Exception Caught: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Validation process completed.");
        }
    }
}



#region Explanation
/*
 * Explanation of the Code:

Define the Custom Exception:
--------------------------
The InvalidAgeException class inherits from the Exception class.
Three constructors are defined: one default, one with a custom message, and one for chaining inner exceptions.

Throw the Custom Exception:
--------------------------
The ValidateAge method checks if the age is within the valid range (18 to 60). If not, it throws the InvalidAgeException.

Handle the Exception:
--------------------
The try-catch block in the Main method catches the custom exception and provides a specific error message.
 * 
 */
#endregion