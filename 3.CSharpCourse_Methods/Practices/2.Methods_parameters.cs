using System;

class Methods_Two
{
    static void Main()
    {
        PrintSum(1, 2, 3, 4, 5, 6);

        PrintSum(10, 20, 30, 40);

        PrintSum(10);

        int sum = GetSum(20, 40, 67, 10);
        Console.WriteLine(sum);
        
        // Calling the method using named parameters.
        PrintInfo(age: 30, name: "John");

        // Calling the method with or without the age parameter.
        PrintInfoByDefaultAge("John"); // Uses the default age value.
        PrintInfoByDefaultAge("Mary", 35); // Overrides the default age value.

    }

    /// <summary>
    /// Print customer information
    /// </summary>
    /// <param name="name">Customer Name</param>
    /// <param name="age">Customer Age</param>
    static void PrintInfo(string name, int age)
    {
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
    }

    /// <summary>
    /// Print customer information
    /// </summary>
    /// <param name="name">Customer Name</param>
    /// <param name="age">Customer Age</param>

    // make sure optional parameters should be after the required parameters.
    static void PrintInfoByDefaultAge(string name, int age = 25)
    {
        // Method implementation.
        Console.WriteLine("Name and age is ", $"{name} {age}");
    }

    /// <summary>
    /// Print information about the customer with Default name and age
    /// </summary>
    /// <param name="name"></param>
    /// <param name="age"></param>
    static void PrintInfoByDefaultnameandAge(string name="John", int age = 25)
    {
        // Method implementation.
        Console.WriteLine("Name and age is ", $"{name} {age}");
    }



    /// <summary>
    /// Print the sum of the numbers
    /// parameters : Accepting the numbers
    /// 
    /// </summary>
    /// <param name="parameters"></param>
    static void PrintSum(int first , params int[] parameters)
    {
        int sum = 0;
        foreach (int num in parameters)
        {
            sum += num;
        }

        int finalOutput = first + sum;
        Console.WriteLine(finalOutput);
    }

    /// <summary>
    /// Get the sum of the numbers
    /// </summary>
    /// <param name="parameters">Numbers</param>
    /// <returns>int</returns>
    static int GetSum(params int[] parameters)
    {
        int sum = 0;
        foreach (int num in parameters)
        {
            sum += num;
        }
        return sum;
    }

    

    /// <summary>
    /// Print the Customer information
    /// </summary>
    /// <param name="name">Customer Name</param>
    /// <param name="age">By default age is 25</param>
  

   




}

