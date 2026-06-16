using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace TasksAdvancedNamespce
{
    class FileDownloader
    {

        public void DownloadFilesSequential(List<string> fileUrls)
        {
            foreach (var fileUrl in fileUrls)
            {
                DownloadFile(fileUrl);
            }
        }
        public void DownloadFilesParallel(List<string> fileUrls)
        {
            List<Task> tasks = new List<Task>();

            foreach (var fileUrl in fileUrls)
            {
                string currentUrl = fileUrl; // Capture the loop variable

                //Let's consider a real-world scenario where we want to download multiple files from a remote server. We'll compare a sequential approach without Task.Run to a parallelized approach using Task.Run
                tasks.Add(Task.Run(() => DownloadFile(currentUrl)));
            }

            Task.WaitAll(tasks.ToArray());
        }

        private void DownloadFile(string fileUrl)
        {
            Console.WriteLine($"Downloading file from {fileUrl} in parallel.");
            // Simulate file downloading
            Thread.Sleep(2000);
            Console.WriteLine($"Download completed for {fileUrl}.");
        }
    }

    class Program
    {
        static void Main()
        {
            List<string> fileUrls = new List<string>
        {
            "http://example.com/file1.txt",
            "http://example.com/file2.txt",
            "http://example.com/file3.txt",
            // ... add more file URLs as needed
        };

            FileDownloader fileDownloader = new FileDownloader();
            Console.WriteLine("Downloading with Tasks:");
            // Record start time for downloading with tasks
            var taskStartTime = DateTime.Now;

            //fileDownloader.DownloadFilesParallel(fileUrls);  // Taking 2 secs

            fileDownloader.DownloadFilesSequential(fileUrls);  // Taking 6 secs


            // Record end time for downloading with tasks

            var taskEndTime = DateTime.Now;

            // Calculate elapsed time for downloading with tasks
            var taskElapsedTime = taskEndTime - taskStartTime;
            Console.WriteLine($"Downloading with tasks completed. Total elapsed time: {taskElapsedTime.TotalMilliseconds} ms.");

            // Keep console window open
            Console.ReadLine();

            //fileDownloader.DownloadFilesSequential(fileUrls);

            Console.WriteLine("All files downloaded in parallel.");
        }
    }
}
