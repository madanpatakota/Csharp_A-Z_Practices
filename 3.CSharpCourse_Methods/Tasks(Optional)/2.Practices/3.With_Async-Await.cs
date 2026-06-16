using System;
using System.Threading;
using System.Threading.Tasks;


namespace AsyncAwaitWorkDevelopers
{
    #region Async-Await

    //The async and await keywords in C# are used to work with asynchronous programming. Asynchronous programming allows you to perform operations concurrently without blocking the main thread of your application....


    // In Await section we will be wait uptot get the response. then only we can proceed the next step . Mean while   caller can check other operations.

    #endregion
    class WorkItems
    {
        public static void JavascriptWorkItem()
        {
            var startTime = DateTime.Now;
            // Simulate file downloading
            Thread.Sleep(2000);  // incase 2000 means 2 seconds

            // Record end time
            var endTime = DateTime.Now;
            // Calculate elapsed time
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"Completed the task for Rajesh and his Elapsed time: {elapsedTime} ms.");
        }
        public static void TypescriptWorkItem()
        {
            var startTime = DateTime.Now;
            // Simulate file downloading
            Thread.Sleep(3000);  // incase 3000 means 3 seconds
            // Record end time
            var endTime = DateTime.Now;
            // Calculate elapsed time
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"Completed the task for Rajeswar and his Elapsed time: {elapsedTime} ms.");
        }
        public static void HTMLWorkItem()
        {
            var startTime = DateTime.Now;
            // Simulate file downloading
            Thread.Sleep(4000);  // incase 4000 means 4 seconds
            // Record end time
            var endTime = DateTime.Now;
            // Calculate elapsed time
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"Completed the task for Malleswari and her Elapsed time: {elapsedTime} ms.");
        }
        public static void CsharpWorkItem()
        {
            var startTime = DateTime.Now;
            // Simulate file downloading
            Thread.Sleep(5000);  // incase 5000 means 5 seconds
            // Record end time
            var endTime = DateTime.Now;
            // Calculate elapsed time
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"Completed the task for Priyanka and her Elapsed time: {elapsedTime} ms.");
        }
        //The Way you are handle the workitems
    }
    class DeveloperAssignments
    {
        public static Task RajeshWorkItem()
        {
            return Task.Run(() =>
            {
                WorkItems.JavascriptWorkItem();
            });
        }
        public static Task MalleswariWorkItem()
        {
            return Task.Run(() =>
            {
                WorkItems.HTMLWorkItem();
            });
        }
        public static Task RajeswarWorkItem()
        {
            return Task.Run(() =>
            {
                WorkItems.CsharpWorkItem();
            });
        }
        public static Task PriyankaWorkItem()
        {
            return Task.Run(() =>
            {
                WorkItems.TypescriptWorkItem();
            });
        }

    }
    class Program
    {
        async static void Main()
        {
            Task taskRajesh = DeveloperAssignments.RajeshWorkItem();
            Task taskMalleswari = DeveloperAssignments.MalleswariWorkItem();
            Task taskRajeswar = DeveloperAssignments.RajeswarWorkItem();
            Task taskPriyanka = DeveloperAssignments.PriyankaWorkItem();

            /**********For based on the Tasks ***********/
            var taskStartTime = DateTime.Now;
            Console.WriteLine($"\nTotal time of Developers before wait     {taskStartTime}");
            await Task.WhenAll(taskRajesh, taskPriyanka, taskMalleswari, taskRajeswar);

            // Record end time for downloading with tasks
            var taskEndTime = DateTime.Now;
            // Calculate elapsed time for downloading with tasks
            var taskElapsedTime = taskEndTime - taskStartTime;
            Console.WriteLine($"\nTotal time of Developers after wait{taskElapsedTime}");

            // Keep console window open
            Console.ReadLine();
        }

    }
}
