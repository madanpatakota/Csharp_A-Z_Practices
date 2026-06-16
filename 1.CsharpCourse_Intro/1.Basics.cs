using System;


/// <summary>
///  Covers how to debug the code . 
///  Use Ctrl+f5 for run the propram without debug
///  
///  Use f5 for run the program with debug mode
///  Use F10 for next statement(nothing but line)
///  Use F11 for jump into the method
///  Use F9  for put the break point where do you want to stop the csharp compiler while running
///  
/// </summary>
/// 
// File name and classname can be different or same.
// ClassName always Starts with UpperCase(recommanded)

// Diff between camelCase and PascalCase is that in camelCase first letter is small and in PascalCase first letter is capital.
class Basics
{

    /*
       1 . Do't write multiple Main entry in the single Class
       2 . Every class can accept the single entry i.e. Main method
       3 . YOu can create the multiple methods(Non-Main methods)
     */
    static void Main() 
    {
        /*
         *  Member calling
        */
        Console.WriteLine("-----------------------------------------------------"); 
        // Console is a class and WriteLine is a method in Console class

        Console.WriteLine("*********Main method *********");
        Console.WriteLine("My First Message i.e. Hello World");

        Console.WriteLine("For read the Message Please enter any name");

        /*References of type starts with smallcase(Recommanded)*/

        string value = Console.ReadLine();
        //string is nothing but collection of charcters.

        //Adding the value to the string
        Console.WriteLine("Name is : " + value);

        Console.WriteLine("-----------------------------------------------------");

        DisplayMessages();
    }

    /*Member declartaion*/
    /*Non Main method Names should start with UpperCase */
    static void DisplayMessages()
    {
        Console.WriteLine("*********DisplayMessages method *********");

        Console.WriteLine("Please enter the first name ? ");

        string firstName = Console.ReadLine();
        //Console.WriteLine(firstName);

        Console.WriteLine("Please enter the last name ? ");
        string lastName = Console.ReadLine();
        //Console.WriteLine(lastName);

        string fullName = firstName + lastName;
        Console.WriteLine("FullName is " + fullName);

        /*
         *  While debug mode Use ReadLine() method in Console Class . so that we can pause the Execution.
         */

        Console.ReadLine();

    }

    static void ReadMessage()
    {
        Console.WriteLine("Read Message");
    }

}
