using System;
using System.Threading.Tasks;


namespace WithAsyncAwaitNamespace
{
    #region Async-Await

    //The async and await keywords in C# are used to work with asynchronous programming. Asynchronous programming allows you to perform operations concurrently without blocking the main thread of your application....


    // In Await section we will be wait uptot get the response. then only we can proceed the next step . Mean while   caller can check other operations.

    #endregion
    class Program
    {
        static async Task Main()
        {
            await PerformTasksWithAsyncAwait();

            Console.WriteLine("Main method completed.");
        }

        static async Task PerformTasksWithAsyncAwait()
        {
            Console.WriteLine("Performing tasks with async/await.");

            // Start the first CPU-bound task asynchronously
            Task<int> task1 = PerformComputationAsync(1, 2);

            // Start the second CPU-bound task asynchronously
            Task<int> task2 = PerformComputationAsync(3, 4);

            // Continue with other work while the tasks are in progress

            // Await the completion of both tasks
            int result1 = await task1;
            int result2 = await task2;

            Console.WriteLine($"Results: {result1}, {result2}");
            Console.WriteLine("Tasks completed with async/await.");
        }

        static async Task<int> PerformComputationAsync(int a, int b)
        {
            Console.WriteLine($"Performing computation for {a} and {b} with async/await.");

            // Simulate asynchronous CPU-bound computation
            await Task.Delay(2000);

            return a + b;
        }
    }
}
