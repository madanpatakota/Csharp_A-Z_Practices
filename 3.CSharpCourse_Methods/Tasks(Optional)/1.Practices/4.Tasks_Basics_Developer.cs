using DeveloperTasks;
using System;
using System.Threading;
using System.Threading.Tasks;

/*PPT Available*/

namespace DevelopersTasks
{

    class Developer
    {
        public string name;
        public string workName;
        public int time;
    }

    class Tasks
    {

        static void JavascriptWorkItem()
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

        static void TypescriptWorkItem()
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

        static void HTMLWorkItem()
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

        static void CsharpWorkItem()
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
        public void MadanWorkItem()
        {
            /*****************For sequential order******************/
            Console.WriteLine("Sequential Downloading:");
            // Record start time for sequential downloading
            var sequentialStartTime = DateTime.Now;

            JavascriptWorkItem();
            HTMLWorkItem();
            TypescriptWorkItem();
            CsharpWorkItem();

            // Record end time for sequential downloading
            var sequentialEndTime = DateTime.Now;
            // Calculate elapsed time for sequential downloading
            var sequentialElapsedTime = sequentialEndTime - sequentialStartTime;
            Console.WriteLine($"Sequential downloading completed. Total elapsed time: {sequentialElapsedTime.TotalMilliseconds} ms.");
        }


        
        public void OrderBasedonTask()
        {
            // Record start time for downloading with tasks
            Task taskRajesh = Task.Run(() =>
               {
                   //RajeshWorkItem();
               });

            Task taskRajeswar = Task.Run(() =>
               {
                   //RajeswerWorkItem();
               });

            Task taskMalleswari = Task.Run(() =>
            {
                //MalleswariWorkItem();
            });

            Task taskPriyanka = Task.Run(() =>
            {
                //PriyankaWorkItem();
            });

            /**********For based on the Tasks ***********/
            var taskStartTime = DateTime.Now;
            Console.WriteLine($"\nTotal time of Developers before wait     {taskStartTime}");
            Task.WhenAll(taskRajesh, taskPriyanka, taskMalleswari, taskRajeswar).Wait();

            // Record end time for downloading with tasks
            var taskEndTime = DateTime.Now;
            // Calculate elapsed time for downloading with tasks
            var taskElapsedTime = taskEndTime - taskStartTime;
            Console.WriteLine($"\nTotal time of Developers after wait{taskElapsedTime}");

            // Keep console window open
            Console.ReadLine();
        }
    
    }

    class Program
    {
        static void Main()
        {

            Tasks tasks = new Tasks();
            //tasks.SequentialOrder();

            Console.WriteLine("***********************************************");

            //tasks.OrderBasedonTask();
            Console.ReadLine();

        }
    }
}



/*Note*
 *   Here in the above code Assigning the Each file download assigning to the one Task. So totally 3 tasks has created for handle the 3 files
 *   So that you got the time for less work.
 */