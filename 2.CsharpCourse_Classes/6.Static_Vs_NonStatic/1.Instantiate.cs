using System;

// Static class
// Static classes cannot be instantiated with the new keyword,
// whereas non-static classes can be instantiated to create objects.

namespace StaticAndNonStaticInstatiate
{
    public static class StaticClass
    {
        public static void PrintMessage()
        {
            Console.WriteLine("This is a static class method.");
        }
    }

    // Non-static class
    public class NonStaticClass
    {
        public void PrintMessage()
        {
            Console.WriteLine("This is a non-static class method.");
        }
    }

    class Program
    {
        static void Main()
        {
            // Static class usage
            // Static classes cannot be instantiated, so we call the method directly using the class name.
            StaticClass.PrintMessage(); // Output: This is a static class method.

            // Non-static class usage
            // Non-static classes can be instantiated, so we create an instance of the class and then call the method.
            NonStaticClass nonStaticObj = new NonStaticClass();
            nonStaticObj.PrintMessage(); // Output: This is a non-static class method.
        }
    }
}


/*
 * In this example:

We have a StaticClass which is a static class containing a method PrintMessage().
We have a NonStaticClass which is a non-static class containing the same method PrintMessage().
When calling the PrintMessage() method of the StaticClass, we do so directly using the class name because static classes cannot be instantiated.
When calling the PrintMessage() method of the NonStaticClass, we create an instance of the class using the new keyword and then call the method on that instance.
 * 
 */
