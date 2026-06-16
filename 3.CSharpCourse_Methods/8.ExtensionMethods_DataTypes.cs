using System;


/*Extension Method : (PPT Available)
 * ------------------
 * An extension method in C# is a feature that allows you to add new methods to existing types (classes, interfaces, or  delegate types) without modifying the original source code of the type. It enables you to extend the functionality of types from external libraries or system types.
 * 
Syntax:
-------
An extension method is a static method defined in a static class. 
The first parameter of the method specifies the type being extended, preceded by the this keyword.
 */


/* we had a discussion about static class right . so that static class i will use here in this concept*/
namespace ExtensitonMethodsNamepsace
{
    public static class StringExtensions
    {
        // Extension method for counting words in a string
        public static int WordCount(this string input)
        {
            // Split the input string into words
            string[] words = input.Split(' ');

            // Return the count of words
            return words.Length;
        }
    }

    class Program
    {
        static void Main()
        {
            // Using the extension method
            string sentence = "Hello, extension methods are powerful!";
            //Here i want to count how many words are available in this sentence.
            //Here in Csharp we do't have the functionlity for get that kind of ouput
            // So i am going to extend the one new method in the string


            int wordCount = sentence.WordCount();

            // Displaying the result
            Console.WriteLine($"Word count: {wordCount}");
        }
    }
}


/*Explanation :

    StringExtensions Class:
    It's a static class that contains extension methods for the string type.
    Extension methods are declared within static classes to distinguish them from regular methods.

    WordCount Extension Method:
    It's an extension method for the string type, allowing you to call it on string instances.
    The method signature includes the this keyword followed by the type (string), indicating that it extends the string type.
    The method name (WordCount) follows the same syntax as regular methods.
    It takes a single parameter (input), which represents the string on which the method is called.

    Method Implementation:
    The method splits the input string (input) into words using the space character (' ') as the delimiter.
    It uses the Split method to create an array of words.
    The number of elements in the array (words.Length) represents the count of words in the string.
    The method returns the count of words as an integer.

*/
