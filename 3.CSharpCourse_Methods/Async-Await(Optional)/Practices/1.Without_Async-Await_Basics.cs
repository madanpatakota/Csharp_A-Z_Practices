using System;
using System.Threading;
using System.Threading.Tasks;


namespace WithoutAsyncAwaitNamespace
{
    class Program
    {
        static void Main()
        {
            Task task = PerformTasksWithoutAsyncAwait();

            // Wait for the task to complete (synchronously)
            task.Wait();

            Console.WriteLine("Main method completed.");
        }

        static Task PerformTasksWithoutAsyncAwait()
        {
            Console.WriteLine("Performing tasks without async/await.");

            // Start the first CPU-bound task
            Task<int> task1 = Task.Run(() => PerformComputation(1, 2));

            // Start the second CPU-bound task
            Task<int> task2 = Task.Run(() => PerformComputation(3, 4));

            // Continue with other work while the tasks are in progress

            // Attach a continuation to the Task for processing the results
            return Task.WhenAll(task1, task2).ContinueWith((resultTask) =>
            {
                int result1 = task1.Result;
                int result2 = task2.Result;

                Console.WriteLine($"Results: {result1}, {result2}");
                Console.WriteLine("Tasks completed without async/await.");
            });
        }

        
        static int PerformComputation(int a, int b)
        {
            Console.WriteLine($"Performing computation for {a} and {b} without async/await.");

            // Simulate CPU-bound computation
            Thread.Sleep(2000);

            return a + b;
        }


    }
}
