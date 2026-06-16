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

namespace ExceptionHandling1
{

    class CarFeatures
    {
        public string FuelStatus { get; set; }
        public string EngineStatus { get; set; }
    }

    class Program
    {


        /// <summary>
        /// Passing the CarFeatures to Agent to start the investigation
        /// </summary>
        /// <param name="carFeatures"></param>

        public static void AgentWork(CarFeatures carFeatures)
        {
            Console.WriteLine("CBI Officer assigned the task to Agent...");
            Console.WriteLine("Agent has started the investigation...");
            Console.WriteLine("Agent is tring to chase the criminal by Car ");

            //Checking the car status
            string carFuelStatus = carFeatures.FuelStatus;        //If carFeatures is null then it will throw NullReferenceException
            string carEngineStatus = carFeatures.EngineStatus;    //If carFeatures is null then it will throw NullReferenceException

            try
            {
                if (carFuelStatus == "Full" && carEngineStatus == "Fine")
                {
                    Console.WriteLine("Agent has successfully chased the criminal...");
                }
                else
                {
                    Console.WriteLine("Car has issues: Fuel Status = {0}, Engine Status = {1}.", carFuelStatus ?? "Unknown", carEngineStatus ?? "Unknown");
                    Console.WriteLine("Agent switches to alternative methods to continue the mission...");
                }

                /*
                 *  Recommended Code this. (or) you can do like this also
                 
                if (carFeatures == null)
                {
                    throw new NullReferenceException("Hello Boss.......An error occurred. Here carFeatures are null Going by Walk to catch the Criminal.."); // Here you can pass your own message
                }

                if(carEngineStatus != "Fine" || carFuelStatus != "Full")
                {
                    throw new ArgumentOutOfRangeException("Hello Boss......An error occurred. Here carEngine or carFuel is giving issue Going by Other Vehicle to catch the Criminal.. "); // Here you can pass your own message
                }
                */
            }
            catch (NullReferenceException ex)
            {
                Console.WriteLine("Hello Boss.......An error occurred . The error is : " + ex.Message);
                Console.WriteLine("Going by Walk to catch the Criminal..");
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine("Hello Boss......An error occurred. The Error is " + ex.Message);
                Console.WriteLine("Going by Other Vehicle to catch the Criminal..");
            }

            /*
             * To handle the any kind of issue.
             * catch(Exception ex)   
             * {
             *     Console.WriteLine(ex.Message);
             * }
             * 
             */


            finally
            {
                Console.WriteLine("Agent has completed the investigation...");
            }

            Console.WriteLine("Agent has submitted the report to CBI Officer...");

        }


        static void Main()
        {

            //Case Study : 1
            CarFeatures carFeatures1 = new CarFeatures { FuelStatus = "Full", EngineStatus = "Fine" };
            Program.AgentWork(carFeatures1); //Passing the carFeatures

            //Case Study : 2
            CarFeatures carFeatures2 = null;
            Program.AgentWork(carFeatures2); //Passing the carFeatures


            Console.WriteLine("Agent starts other works....");
            Console.WriteLine("Agent *****************************");
            Console.WriteLine("Agent *****************************");


        }
    }
}



/*
 * Important Points for Exception Handling:
 * ----------------------------------------
 * 
 * 1. Validate Input Values:
 *    Always ensure that the input values passed into methods or functions are properly validated before processing.
 * 
 * 2. Use Try-Catch Blocks:
 *    Implement try-catch blocks to gracefully handle exceptions and prevent the program from crashing.
 * 
 * 3. Expect Invalid Data:
 *    Never assume that the values provided by the user or external systems are always correct or valid.
 * 
 * 4. Log Exceptions:
 *    Maintain proper logging for all exceptions to help debug and trace issues in production environments.
 * 
 * 5. Avoid Overusing Exceptions:
 *    Use exceptions for exceptional scenarios only. Do not use them to control regular program flow.
 * 
 * 6. Use Finally Blocks:
 *    When necessary, use finally to clean up resources like closing files, database connections, or releasing memory.
 * 
 * 7. Provide Meaningful Messages:
 *    Include clear and descriptive error messages to help users or developers understand the nature of the exception.
 * 
 * 8. Handle Specific Exceptions:
 *    Catch specific exceptions (e.g., NullReferenceException, ArgumentOutOfRangeException) instead of using a general Exception block wherever possible for better clarity and control.
 */