using System;
using System.Threading.Tasks;

/*
    This program demonstrates how to assign tasks to multiple developers (students) asynchronously and track their progress.
    1. Each student is assigned a CSharp task.
    2. Tasks are executed asynchronously to allow concurrent execution.
    3. The status of each developer is displayed as they complete their tasks.
    4. The total elapsed time for all tasks is calculated and displayed.
*/

namespace StudentTasksIntermediate
{
    class StudentTaskResult
    {
        public string StudentName { get; set; }
        public int TaskDurationInSeconds { get; set; }
        public string Status { get; set; }
    }

    class StudentTasks
    {
        /// <summary>
        /// Simulates a CSharp task assigned to Peter and returns a model with the result.
        /// </summary>
        public static async Task<StudentTaskResult> AssignCSharpTaskToPeterAsync()
        {
            string studentName = "Peter";
            int taskDuration = 3000; // 3 seconds

            Console.WriteLine($"{studentName} started working on the CSharp task...");

            // Simulate task execution time
            await Task.Delay(taskDuration);

            Console.WriteLine($"{studentName} completed the CSharp task in {taskDuration / 1000} seconds.");
            return new StudentTaskResult
            {
                StudentName = studentName,
                TaskDurationInSeconds = taskDuration / 1000,
                Status = "Task completed"
            };
        }

        /// <summary>
        /// Simulates a CSharp task assigned to Mohan and returns a model with the result.
        /// </summary>
        public static async Task<StudentTaskResult> AssignCSharpTaskToMohanAsync()
        {
            string studentName = "Mohan";
            int taskDuration = 4000; // 4 seconds

            Console.WriteLine($"{studentName} started working on the CSharp task...");

            // Simulate task execution time
            await Task.Delay(taskDuration);

            Console.WriteLine($"{studentName} completed the CSharp task in {taskDuration / 1000} seconds.");
            return new StudentTaskResult
            {
                StudentName = studentName,
                TaskDurationInSeconds = taskDuration / 1000,
                Status = "Task completed"
            };
        }

        /// <summary>
        /// Simulates a CSharp task assigned to Chandra and returns a model with the result.
        /// </summary>
        public static async Task<StudentTaskResult> AssignCSharpTaskToChandraAsync()
        {
            string studentName = "Chandra";
            int taskDuration = 5000; // 5 seconds

            Console.WriteLine($"{studentName} started working on the CSharp task...");

            // Simulate task execution time
            await Task.Delay(taskDuration);

            Console.WriteLine($"{studentName} completed the CSharp task in {taskDuration / 1000} seconds.");
            return new StudentTaskResult
            {
                StudentName = studentName,
                TaskDurationInSeconds = taskDuration / 1000,
                Status = "Task completed"
            };
        }
    }

    class Trainer
    {
        public static async Task TrackStudentTasksAsync()
        {
            Console.WriteLine("Starting to track student tasks...");

            // Record start time for tracking tasks
            var startTime = DateTime.Now;

            // Process each student's task separately
            var peterResult = await TrackPeterTaskAsync();
            var mohanResult = await TrackMohanTaskAsync();
            var chandraResult = await TrackChandraTaskAsync();

            // Display results
            Console.WriteLine($"{peterResult.StudentName}: {peterResult.Status} in {peterResult.TaskDurationInSeconds} seconds.");
            Console.WriteLine($"{mohanResult.StudentName}: {mohanResult.Status} in {mohanResult.TaskDurationInSeconds} seconds.");
            Console.WriteLine($"{chandraResult.StudentName}: {chandraResult.Status} in {chandraResult.TaskDurationInSeconds} seconds.");

            // Record end time for tracking tasks
            var endTime = DateTime.Now;
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"All students completed their tasks. Total elapsed time: {elapsedTime.TotalSeconds} seconds.");
        }

        private static async Task<StudentTaskResult> TrackPeterTaskAsync()
        {
            return await StudentTasks.AssignCSharpTaskToPeterAsync();
        }

        private static async Task<StudentTaskResult> TrackMohanTaskAsync()
        {
            return await StudentTasks.AssignCSharpTaskToMohanAsync();
        }

        private static async Task<StudentTaskResult> TrackChandraTaskAsync()
        {
            return await StudentTasks.AssignCSharpTaskToChandraAsync();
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


#region Explanation
/*Explanation
 * 
 * 1. In this code snippet, we have a StudentTasks class with three asynchronous methods: AssignCSharpTaskToPeterAsync, AssignCSharpTaskToMohanAsync, and AssignCSharpTaskToChandraAsync.
 * 2. Each method simulates a CSharp task assigned to a student (Peter, Mohan, or Chandra) and returns the status after completion.
 * 3. The Trainer class has a TrackStudentTasksAsync method that tracks the progress of the students' tasks.
 * 4. In the Main method, we call the TrackStudentTasksAsync method to assign tasks to students asynchronously and track their progress.
 * 5. The TrackStudentTasksAsync method processes each student's task separately using 'await' and displays the results after completion.
 * 6. The output of the program will show the start and completion times for each student's task, as well as the total elapsed time for all tasks.
 * 7. This program demonstrates how to assign tasks to multiple developers (students) asynchronously, track their progress, and display the results after completion.
 * 8. The use of 'async' and 'await' keywords allows for asynchronous execution of tasks, improving efficiency by executing tasks concurrently.
 * 9. The Trainer class encapsulates the logic for tracking student tasks, while the StudentTasks class simulates the CSharp tasks assigned to each student.
 * 10. The Main method calls the TrackStudentTasksAsync method to initiate the asynchronous processing of tasks and display the results after completion.
 * 
 */
#endregion