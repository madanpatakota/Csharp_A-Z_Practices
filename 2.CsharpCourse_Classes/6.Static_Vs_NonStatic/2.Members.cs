using System;
namespace StaticAndNonStaticMembers
{
    public class EmployeeNonStaticLogger
    {
        public static int EmployeesList = 0; // Instance member to count log messages


        public void LogMessage(string message)
        {
            Console.WriteLine($"[LOG] {message}");
            EmployeesList++;
            //employeesList++; 
        }

        /// <summary>
        /// Here we are going to get the total number of messages
        /// </summary>
        /// <returns></returns>
        public int GetMessageCount()
        {
            return EmployeesList;
        }
        //Madan mohan
    }


    // Static classes can only contain static members (methods, fields, properties),
    // while non-static classes can contain both static and instance members.
    public static class EmployeeStaticLogger
    {
        public static int EmployeesList = 0; // Static member to count log messages

        public static void LogMessage(string message)
        {
            Console.WriteLine($"[LOG] {message}");
            EmployeesList++;
        }
        /// <summary>
        ///  Here we are going to get the total number of messages
        /// </summary>
        /// <returns></returns>
        public static int GetMessageCount()
        {
            return EmployeesList;
        }
    }

  
    class Program
    {
        static void Main()
        {
            // Using the static logger
            EmployeeStaticLogger.LogMessage("John has joined on 01-10-2021"); // Here i am not creating the any instance for static class.
            EmployeeStaticLogger.LogMessage("Robert has joined on 01-11-2021");

            Console.WriteLine($"Total static log messages: {EmployeeStaticLogger.GetMessageCount()}");


            Console.WriteLine("------------------------------------------");
            // Using the non-static logger
            EmployeeNonStaticLogger nonStaticLogger = new EmployeeNonStaticLogger();
            // Here we are creating an instance of the class.
            nonStaticLogger.LogMessage("John has joined on 01-10-2021");
            //Every instance we are going to create the new Employee.
            nonStaticLogger.LogMessage("Robert has joined on 01-11-2021");
            Console.WriteLine($"Total non-static log messages: {nonStaticLogger.GetMessageCount()}"); // Output: 2

            Console.ReadLine();
        }
    }

}

/*
 * In this single example:

EmployeeStaticLogger is a static class with static members to log messages and count the total number of logged messages.
EmployeeNonStaticLogger is a non-static class with instance members to log messages and count the total number of logged messages, each instance maintains its own count.

In the Main method, we demonstrate logging messages using both the static and non-static loggers, and we display the total number of logged messages for each.


Static Members: Use when the data or behavior should be shared across all instances and accessed directly via the class itself. For example, a configuration setting that applies application-wide.

Non-Static Members: Use when the data or behavior is specific to an instance of a class, meaning each object should maintain its own state. For example, the properties of individual objects like a user's profile.


 * 
 */