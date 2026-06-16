using DeveloperTasks;
using System;
using System.Threading;
using System.Threading.Tasks;

/*PPT Available*/

namespace ParllelWorkItems
{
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



    /*
     *  Here we are going to assign the workitems to the developers and we are going to handle the workitems parallely
     *  and we are going to calculate the time taken by the developers to complete the workitems
     *  So that we can able to know the time taken by the developers to complete the workitems
     *  
     *  Here Task is nothing but the thread which is used to handle the workitems parallely and we are going to wait for the completion of the workitems
     *  Task we are going to use in the place of Thread to handle the workitems parallely
     *  
     *  For example : If you have 3 workitems and you are going to assign the workitems to the 3 developers and you are going to handle the workitems parallely
     * 
     */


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
        static void Main()
        {

            Task taskRajesh     = DeveloperAssignments.RajeshWorkItem();
            Task taskMalleswari = DeveloperAssignments.MalleswariWorkItem();
            Task taskRajeswar   = DeveloperAssignments.RajeswarWorkItem();
            Task taskPriyanka   = DeveloperAssignments.PriyankaWorkItem();

            /**********For based on the Tasks ***********/
            var taskStartTime = DateTime.Now;
            Console.WriteLine($"\nTotal time of Developers before wait     {taskStartTime}");
            Task.WhenAll(taskRajesh, taskPriyanka, taskMalleswari, taskRajeswar).Wait();
            //Task.WaitAll(taskRajesh, taskPriyanka, taskMalleswari, taskRajeswar);
            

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



/*Note*
 *   Here in the above code Assigning the Each file download assigning to the one Task. So totally 3 tasks has created for handle the 3 files
 *   So that you got the time for less work.
 */