//using DeveloperTasks;
using System;
using System.Threading;
using System.Threading.Tasks;


/*
    Here this Program is about Gives the Demo on Csharp
    1. WorkItems is the class which is used to prepare the documentation, PPTs and Notes.
    2. Trainer is the class which is used to call the WorkItems.
    3. In the Main method Trainer.Works() is called to perform the WorkItems.
    4. In the WorkItems class PrepareWordDocumentation, PreparePPTsPresentation and PrepareNotes are the methods which are used to download the files.
    5. Thread.Sleep is used to make the delay the time manually. Example 2000 means 2 seconds.
    6. Here Every method return type is void. So that we are not returning any value.(We will implement non-void methods in next example)
    7. The main goal of this program is to show the sequential order of the work items and how much time it will take to complete the work items.
 
 */



#region What is Synhronous call ?
/* What is Synchrous call ?
 * A : Synchronous call means that the program will wait for the method to complete before moving on to the next line of code.
*/
#endregion


namespace AsyncCalls
{
    class TodoList
    {
        /// <summary>
        ///  Prepare the documentation
        /// </summary>
        public async static Task FirstTask()
        {
            Task task = Task.Run(() =>
            {
                Console.WriteLine($"Task 1 completed");
            });
            await task;
        }

        public async static Task SecondTask()
        {
            Task task = Task.Run(() =>
            {
                Console.WriteLine($"Task 2 completed");
            });
            await task;
        }

        public async static Task ThirdTask()
        {
            
            Task task = Task.Run(() =>
            {
                Console.WriteLine($"Task 3 completed");
            });
            await task;

        }


    }


    class Programs
    {
        static async void Main()
        {
           await  TodoList.FirstTask();
           await  TodoList.SecondTask();
           await  TodoList.ThirdTask();
        }
    }
}



/*Note*
 * As per disucssion last prgrom here the problem is Main thread is synchronosu right  . so lets fix this.
 */