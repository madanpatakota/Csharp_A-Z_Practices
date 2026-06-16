//using DeveloperTasks;
using System;
using System.Threading;
using System.Threading.Tasks;


/*
    Here this Program is about Gives the Demo on Csharp
    1. WorkItems is the class which is used to prepare the documentation, PPTs and Notes.
    2. Trainer is the class which is used to call the WorkItems.
    3. In the Main method Trainer.Works() is called to perform the WorkItems.
    4. In the WorkItems class PrepareWordDocumentation, PreparePPTsPresentation and PrepareNotes are the methods which are used to download the files.
    5. Thread.Sleep is used to make the delay the time manually. Example 2000 means 2 seconds.
    6. Here Every method return type is void. So that we are not returning any value.(We will implement non-void methods in next example)
    7. The main goal of this program is to show the sequential order of the work items and how much time it will take to complete the work items.
 
 */



#region What is Synhronous call ?
/* What is Synchrous call ?
 * A : Synchronous call means that the program will wait for the method to complete before moving on to the next line of code.
*/
#endregion


namespace SynchronousCallsSystem_1
{
    class WorkItems
    {
        /// <summary>
        ///  Prepare the documentation
        /// </summary>
        public static void PrepareWordDocumentation()
        {
            Console.WriteLine($"Prepare Word Documentation");
        }

        /// <summary>
        /// This method is used to download the Typescript file
        /// </summary>
        public static void PreparePPTsPresentation()
        {
            Console.WriteLine($"Prepare PPT Documentation");
        }

        /// <summary>
        /// This method is used to download the HTML file
        /// </summary>
        public static void PrepareNotes()
        {
            Console.WriteLine($"Prepare Notes");
        }


    }

    class Trainer
    {
        public static void Works()
        {
            /*****************For sequential order******************/
            Console.WriteLine("Sequential Works - Step By Step");
           
            WorkItems.PrepareWordDocumentation();
            WorkItems.PreparePPTsPresentation();
            WorkItems.PrepareNotes();


            Console.WriteLine("All Tasks are completed");
        }


        
        /// <summary>
        /// Emergency Work of the trainer
        /// </summary>
        public static void EmergencyWork()
        {
            #region Here Now Trainer Work.
            //Explain this before end of the Call
            ////Check the other work.
            string trainerStatus = "Trainer is going outside for an emergency task";
            Console.WriteLine($"Trainer Status: {trainerStatus}");

            #endregion
        }

    }

    class Program
    {
        static void Main()
        {
            Trainer.Works();
            Console.ReadLine();
        }
    }
}



/*Note*
 *   Here in the above code Assigning the Each file download assigning to the one Task.
 *   So totally 3 tasks has created for handle the 3 files
 *   So that you got the time for less work.
 */
