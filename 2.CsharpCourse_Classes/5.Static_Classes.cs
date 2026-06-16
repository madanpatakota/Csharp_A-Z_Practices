using System;


/*
 *   What is the static class ?
 *   A static class in C# is a class that cannot be instantiated and can only contain static members.

 *   What is the use of the static class?
 *   The use of a static class lies in providing a container for methods and properties that are not associated with specific instances of a class but are related to the class itself
 *   
 *   Static members being called by class itself.
 *   
 *   By using Static class we can create the our own methods
 */


/// <summary>
///  In logger system whatever user doing the activites we can view those activities in the format of messages.
///  
/// Example : If user insert the record in logger system we can get the information what he has inserted the record and timing
/// </summary>

static class Logger
{
    //fields
    static string logFile = "application1.log";
    static string logFileDescription = "You have logged in the App At Mar-05-2025 at 1:00PM";

    //Properties
    static string LogFile { get; set; }


    //Static constuctor cannot be take the parameters.
    static Logger()
    {
        logFile = "application2.log";
        logFileDescription = "You have logged in the App At Mar-05-2025 at 1:01PM";
    }


    // Internal static method to format and display log messages
    static void LogMessage(string level, string message)
    {
        Console.WriteLine($"{DateTime.Now} [{level}] {message}");
    }

    // Static method to log informational messages
    static void LogInfo(string message)
    {
        //Math.Round();
        LogMessage("INFO", message);
    }

    // Static method to log warning messages
    static void LogWarning(string message)
    {
        LogMessage("WARNING", message);
    }

    // Static method to log error messages
    static void LogError(string message)
    {
        LogMessage("ERROR", message);
    }

    static void Main()
    {
        Console.WriteLine($"Log file name is {Logger.logFile}");
        // Using static methods from the static class to log messages
        // Here if you observe i did't create the any instance of the class.
        // Directly i am calling method by class which declared by static 
        Logger.LogInfo("Application started.");
        Logger.LogWarning("You have entered the wrong password three times. If you enter it incorrectly again, your account will be locked for at least one hour");
        Logger.LogError("Something is Wrong...Please try again after sometime.");

        // Additional application logic...
        Logger.LogInfo("Application stopped.");
    }
}


