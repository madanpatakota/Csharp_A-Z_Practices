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


namespace AsyncWithAwaitCallSystem
{
    class WorkItems
    {
        /// <summary>
        ///  Prepare the documentation
        /// </summary>
        public async static Task PrepareWordDocumentation()
        {
            //Thread.Sleep(2000); 
            await Task.Delay(2000);
            Console.WriteLine($"Completed the Word Doucmentation");
        }

        /// <summary>
        /// This method is used to download the Typescript file
        /// </summary>
        public async  static Task PreparePPTsPresentation()
        {
            await Task.Delay(9000);
            Console.WriteLine($"Completed the the PPTs Presentation (Task 2)");
        }

        /// <summary>
        /// This method is used to download the HTML file
        /// </summary>
        public async static Task PrepareNotes()
        {
            await Task.Delay(5000);
            Console.WriteLine($"Completed the Notes (Task 3)");
        }


    }

    class Trainer
    {
        public async static Task LetsStart()
        {
            /*****************For sequential order******************/
            //Console.WriteLine("Sequential Works - Step By Step");
            // Record start time for sequential downloading
            //var preparationStartTime = DateTime.Now;

            //Task.Run()

            //Here we can pass the void or non-void Methods..

            //Ravi Work
            //Task.Run(() => { WorkItems.PrepareWordDocumentation(); });
            await WorkItems.PrepareWordDocumentation();

            //RaghuWork
            //Task.Run(() => { WorkItems.PreparePPTsPresentation(); });
            await WorkItems.PreparePPTsPresentation();

            //RamuWork
            //Task.Run(() => { WorkItems.PrepareNotes(); });
            await WorkItems.PrepareNotes();



            // Record end time for sequential downloading
            //var preparationEndTime = DateTime.Now;
            // Calculate elapsed time for sequential downloading
            //var sequentialElapsedTime = preparationEndTime - preparationStartTime;
            //Console.WriteLine($"Completed Documentation.  Elapsed time: {sequentialElapsedTime.TotalSeconds} Seconds.");
        }

        /// <summary>
        /// Emergency Work of the trainer
        /// </summary>
        public async static Task EmergencyWork()
        {
            #region Here Now Trainer Work.
            //Explain this before end of the Call
            ////Check the other work.
            ///

            await Task.Delay(3000);
            string trainerStatus = "Trainer is going outside for an emergency task";
            Console.WriteLine($"Trainer Status: {trainerStatus}");

            #endregion
        }

    }

    class Program
    {
        static async Task Main()
        {
            await Trainer.LetsStart();
            await Trainer.EmergencyWork();


            Console.ReadLine();
        }
    }
}



/*Note*
 *   Here in the above code Assigning the Each file download assigning to the one Task. So totally 3 tasks has created for handle the 3 files
 *   So that you got the time for less work.
 */