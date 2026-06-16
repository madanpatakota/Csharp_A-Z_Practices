using System;
using System.Threading.Tasks;

/*
    This program demonstrates how to assign tasks to multiple developers (students) asynchronously and track their progress.
    1. Each student is assigned a CSharp task.
    2. Here students are Peter , Mohan and Chandra
    3. Each student is taking some time.
    4. Here Target how long taken for all tasks completion

*/

namespace AsynchronousStudentTasks
{
    class StudentTasks
    {
        /// <summary>
        /// Simulates a CSharp task assigned to Peter and returns the status.
        /// </summary>
        public static async Task<string> AssignCSharpTaskToPeterAsync()
        {
            string studentName = "Peter";
            int taskDuration = 3000; // 3 seconds

            Console.WriteLine($"{studentName} started working on the CSharp task...");

            // Simulate task execution time
            await Task.Delay(taskDuration);

            Console.WriteLine($"{studentName} completed the CSharp task in {taskDuration / 1000} seconds.");
            return $"{studentName}: Task completed in {taskDuration / 1000} seconds.";
        }

        /// <summary>
        /// Simulates a CSharp task assigned to Mohan and returns the status.
        /// </summary>
        public static async Task<string> AssignCSharpTaskToMohanAsync()
        {
            string studentName = "Mohan";
            int taskDuration = 4000; // 4 seconds

            Console.WriteLine($"{studentName} started working on the CSharp task...");

            // Simulate task execution time
            await Task.Delay(taskDuration);

            Console.WriteLine($"{studentName} completed the CSharp task in {taskDuration / 1000} seconds.");
            return $"{studentName}: Task completed in {taskDuration / 1000} seconds.";
        }

        /// <summary>
        /// Simulates a CSharp task assigned to Chandra and returns the status.
        /// </summary>
        public static async Task<string> AssignCSharpTaskToChandraAsync()
        {
            string studentName = "Chandra";
            int taskDuration = 5000; // 5 seconds

            Console.WriteLine($"{studentName} started working on the CSharp task...");

            // Simulate task execution time
            await Task.Delay(taskDuration);

            Console.WriteLine($"{studentName} completed the CSharp task in {taskDuration / 1000} seconds.");
            return $"{studentName}: Task completed in {taskDuration / 1000} seconds.";
        }
    }

    class Trainer
    {
        public static async Task TrackStudentTasksAsync()
        {
            Console.WriteLine("Starting to track student tasks...");

            // Record start time for tracking tasks
            var startTime = DateTime.Now;

            // Assign tasks to students asynchronously
            Task<string> peterTask = StudentTasks.AssignCSharpTaskToPeterAsync();
            Task<string> mohanTask = StudentTasks.AssignCSharpTaskToMohanAsync();
            Task<string> chandraTask = StudentTasks.AssignCSharpTaskToChandraAsync();

            // Wait for all tasks to complete and collect their results
            var results = await Task.WhenAll(peterTask, mohanTask, chandraTask);

            // Display results
            foreach (var result in results)
            {
                Console.WriteLine(result);
            }

            // Record end time for tracking tasks
            var endTime = DateTime.Now;
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"All students completed their tasks. Total elapsed time: {elapsedTime.TotalSeconds} seconds.");
        }
    }

    class Program
    {
        static async Task Main()
        {
            await Trainer.TrackStudentTasksAsync();
            Console.ReadLine();
        }
    }
}


/* Explanation
 *  1. In this code snippet, we have a StudentTasks class with three asynchronous methods: AssignCSharpTaskToPeterAsync, AssignCSharpTaskToMohanAsync, and AssignCSharpTaskToChandraAsync.
 *  2. Each method simulates a CSharp task assigned to a student (Peter, Mohan, or Chandra) and returns the status after completion.
 *  3. The Trainer class has a TrackStudentTasksAsync method that tracks the progress of the students' tasks.
 *  4. In the Main method, we call the TrackStudentTasksAsync method to assign tasks to students asynchronously and track their progress.
 *  5. We use Task.WhenAll to wait for all tasks to complete and collect their results before displaying them.
 *  6. The output of the program will show the start and completion times for each student's task, as well as the total elapsed time for all tasks.
 *  7. This program demonstrates how to assign tasks to multiple developers (students) asynchronously and track their progress, improving efficiency by executing tasks concurrently.
 * 
 */