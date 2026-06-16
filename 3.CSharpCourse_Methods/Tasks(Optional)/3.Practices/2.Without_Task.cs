using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace TaskSampleSystem
{
     class TaskSample1
    {

        public static int GetPPTWorks()
        {
            Console.WriteLine($"first Thread ID: {Thread.CurrentThread.ManagedThreadId}");
            return 1;
        }

        public static int GetPPTWorks1()
        {
            Console.WriteLine($"first Thread ID: {Thread.CurrentThread.ManagedThreadId}");
            return 1;
            
        }

        static void Main()
        {
            Console.WriteLine($"Main Thread ID: {Thread.CurrentThread.ManagedThreadId}");
            GetPPTWorks();
            GetPPTWorks1();
            Console.ReadLine();
        }
    }


    //class TaskSample1
    //{

    //    public static int GetPPTWorks()
    //    {
    //        return 1;
    //    }

    //    static void Main()
    //    {
    //        int getworks = GetPPTWorks();
    //        Console.WriteLine($"Main Thread ID: {Thread.CurrentThread.ManagedThreadId}");
    //        Console.WriteLine(getworks);
    //        //task1.Start();
    //        Console.ReadLine();

    //    }
    //}
}
