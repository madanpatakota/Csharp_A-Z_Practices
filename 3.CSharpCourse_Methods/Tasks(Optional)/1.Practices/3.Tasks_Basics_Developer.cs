using System;
using System.Threading;
using System.Threading.Tasks;

/*PPT Available*/

namespace DeveloperTasks
{

    class Developer
    {
        public string name;
        public string workName;
        public int time;
    }

    class Tasks
    {
        public static void ShowStatusWithoutTask(Developer developer)
        {
            Console.WriteLine($"task from {developer.name} and taskName is {developer.workName}");
            // Record start time
            var startTime = DateTime.Now;

            // Simulate file downloading
            Thread.Sleep(developer.time);  // incase 2000 means 2 seconds

            // Record end time
            var endTime = DateTime.Now;
            // Calculate elapsed time
            var elapsedTime = endTime - startTime;

            Console.WriteLine($"Completed the task for {developer} and his/her Elapsed time: {elapsedTime.TotalMilliseconds} ms.");
        }

        public static void ShowStatusWithTask(Developer developer)
        {
            Console.WriteLine($"task from {developer.name} and taskName is {developer.workName}");
            // Record start time
            var startTime = DateTime.Now;

            // Simulate file downloading asynchronously
            Task.Run(() =>
            {
                // Simulate file downloading
                Thread.Sleep(developer.time);  // incase 2000 means 2 seconds

                // Record end time
                var endTime = DateTime.Now;
                // Calculate elapsed time
                var elapsedTime = endTime - startTime;

                Console.WriteLine($"Completed the task for {developer} and his/her Elapsed time: {elapsedTime.TotalMilliseconds} ms.");
            });
        }



        public void SequentialOrder()
        {
            Developer[] developers =
        {
            new Developer { name = "Rajesh", workName = "JS:Methods", time = 2000 },
            new Developer { name = "Rajeshkar", workName = "JS:Classes", time = 3000 },
            new Developer { name = "Priyanka", workName = "JS:Datatypes", time = 4000 },
            new Developer { name = "Malleswari", workName = "TS:Strongtypes", time = 4000 }
        };

            /*****************For sequential order******************/
            Console.WriteLine("Sequential Downloading:");
            // Record start time for sequential downloading
            var sequentialStartTime = DateTime.Now;
            foreach (var developer in developers)
            {
                ShowStatusWithoutTask(developer);
            }
            // Record end time for sequential downloading
            var sequentialEndTime = DateTime.Now;
            // Calculate elapsed time for sequential downloading
            var sequentialElapsedTime = sequentialEndTime - sequentialStartTime;
            Console.WriteLine($"Sequential downloading completed. Total elapsed time: {sequentialElapsedTime.TotalMilliseconds} ms.");
        }


        public void OrderBasedonTask()
        {
            Developer[] developers =
        {
            new Developer { name = "Rajesh", workName = "JS:Methods", time = 2000 },
            new Developer { name = "Rajeshkar", workName = "JS:Classes", time = 3000 },
            new Developer { name = "Priyanka", workName = "JS:Datatypes", time = 4000 },
            new Developer { name = "Malleswari", workName = "TS:Strongtypes", time = 4000 }
        };

            /******************************For based on the Tasks **********************/
            Console.WriteLine("\nDownloading with Tasks:");
            // Record start time for downloading with tasks
            var taskStartTime = DateTime.Now;

            foreach (var developer in developers)
            {
                ShowStatusWithTask(developer);
            }
            // Record end time for downloading with tasks
            var taskEndTime = DateTime.Now;
            // Calculate elapsed time for downloading with tasks
            var taskElapsedTime = taskEndTime - taskStartTime;
            Console.WriteLine($"Downloading with tasks completed. Total elapsed time: {taskElapsedTime.TotalMilliseconds} ms.");

            // Keep console window open
            Console.ReadLine();
        }
    }

    class Program
    {
        static void Main()
        {

            Tasks tasks = new Tasks();
            tasks.SequentialOrder();

            Console.WriteLine("***********************************************");

            tasks.OrderBasedonTask();
            Console.ReadLine();

        }
    }
}



/*Note*
 *   Here in the above code Assigning the Each file download assigning to the one Task. So totally 3 tasks has created for handle the 3 files
 *   So that you got the time for less work.
 */