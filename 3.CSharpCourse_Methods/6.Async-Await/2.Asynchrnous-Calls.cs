//using DeveloperTasks;
using System;
using System.Threading;
using System.Threading.Tasks;

/*
    This program demonstrates asynchronous execution of tasks in C#.
    1. WorkItems class now uses asynchronous methods to prepare documentation, PPTs, and notes.
    2. Trainer class calls these asynchronous methods.
    3. In the Main method, Trainer.WorksAsync() is called to perform the work items concurrently.
    4. The PrepareWordDocumentationAsync, PreparePPTsPresentationAsync, and PrepareNotesAsync methods now use Task.Delay instead of Thread.Sleep.
    5. The program showcases how asynchronous programming reduces overall time by executing tasks concurrently.
*/

#region Asynchronous Calls
/*
 *  An asynchronous call allows a program to start a task and continue working on other tasks without waiting for the first task to complete. It is useful for running multiple tasks independently, improving efficiency.
 */
#endregion

namespace AsynchronousCalls
{
    class WorkItems
    {
        /// <summary>
        /// Prepare the documentation asynchronously
        /// </summary>
        public static async Task PrepareWordDocumentationAsync()
        {
            var startTime = DateTime.Now;

            // Simulate time taken to prepare the documentation (2 seconds)
            await Task.Delay(1000); // Changed from Thread.Sleep to Task.Delay

            // Record end time
            var endTime = DateTime.Now;
            // Calculate elapsed time
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"Completed the Documentation. Elapsed time: {elapsedTime.TotalMilliseconds} ms.");
        }

        /// <summary>
        /// Prepare the PPTs asynchronously
        /// </summary>
        public static async Task PreparePPTsPresentationAsync()
        {
            var startTime = DateTime.Now;

            // Simulate time taken to prepare the PPTs (5 seconds)
            await Task.Delay(5000);

            // Record end time
            var endTime = DateTime.Now;
            // Calculate elapsed time
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"Completed the PPTs Presentation. Elapsed time: {elapsedTime.TotalMilliseconds} ms.");
        }

        /// <summary>
        /// Prepare the notes asynchronously
        /// </summary>
        public static async Task PrepareNotesAsync()
        {
            var startTime = DateTime.Now;

            // Simulate time taken to prepare the notes (4 seconds)
            await Task.Delay(4000);

            // Record end time
            var endTime = DateTime.Now;
            // Calculate elapsed time
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"Completed the Notes. Elapsed time: {elapsedTime.TotalMilliseconds} ms.");
        }
    }

    class Trainer
    {
        public static async Task WorksAsync()
        {
            /***************** For concurrent execution ******************/
            Console.WriteLine("Concurrent Works - Running All Tasks Simultaneously");

            // Record start time for concurrent downloading
            var preparationStartTime = DateTime.Now;

            // Start all tasks concurrently
            Task documentationTask = WorkItems.PrepareWordDocumentationAsync();
            Task pptTask           = WorkItems.PreparePPTsPresentationAsync();
            Task notesTask = WorkItems.PrepareNotesAsync();

            // Wait for all tasks to complete
            await Task.WhenAll(documentationTask, pptTask, notesTask);

            // Record end time for concurrent downloading
            var preparationEndTime = DateTime.Now;
            // Calculate elapsed time for concurrent downloading
            var concurrentElapsedTime = preparationEndTime - preparationStartTime;
            Console.WriteLine($"Concurrent downloading completed. Total elapsed time: {concurrentElapsedTime.TotalMilliseconds} ms.");
        }
    }

    class Program
    {
        static async Task Main()
        {
            await Trainer.WorksAsync();
            Console.ReadLine();
        }
    }
}


#region Explanation
/*Explanation 
 * 
 * 1. In this code snippet, we have a WorkItems class with three asynchronous methods: PrepareWordDocumentationAsync, PreparePPTsPresentationAsync, and PrepareNotesAsync.
 * 2. Each method simulates the time taken to prepare documentation, PPTs, and notes asynchronously using Task.Delay.
 * 3. The Trainer class has a WorksAsync method that starts all tasks concurrently and waits for them to complete using Task.WhenAll.
 * 4. In the Main method, we call the WorksAsync method to perform the work items concurrently and calculate the total elapsed time.
 * 5. The output of the program will show the start and completion times for each task, as well as the total elapsed time for all tasks.
 * 
 */
#endregion