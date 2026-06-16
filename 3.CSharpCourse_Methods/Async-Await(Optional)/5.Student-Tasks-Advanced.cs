using System;
using System.Threading.Tasks;

/*
    This program demonstrates how to assign tasks to multiple developers (students) asynchronously and track their progress.
    1. Each student is assigned a CSharp task.
    2. Tasks are executed asynchronously to allow concurrent execution.
    3. The status of each developer is displayed as they complete their tasks.
    4. The total elapsed time for all tasks is calculated and displayed.
*/

namespace StudentTasksAdvanced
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

            // Assign tasks to students asynchronously
            Task<StudentTaskResult> peterTask = StudentTasks.AssignCSharpTaskToPeterAsync();
            Task<StudentTaskResult> mohanTask = StudentTasks.AssignCSharpTaskToMohanAsync();
            Task<StudentTaskResult> chandraTask = StudentTasks.AssignCSharpTaskToChandraAsync();

            // Wait for all tasks to complete and collect their results
            var results = await Task.WhenAll(peterTask, mohanTask, chandraTask);

            // Display results
            // 1. Here we are using foreach loop to display the results of each student
            // 2. We are displaying the student name, status, and task duration in seconds
            // 3. The use of foreach loop is to display the results of each student in the results array.
            foreach (var result in results)
            {
                Console.WriteLine($"{result.StudentName}: {result.Status} in {result.TaskDurationInSeconds} seconds.");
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
