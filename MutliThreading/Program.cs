using System;
using System.Threading;

namespace MultiThreading
{
    class Program
    {
        static void PrintNumbers()
        {
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine($"[Thread 1] Number: {i}");
                Thread.Sleep(500); 
            }
        }

        static void PrintAlphabets()
        {
            for (char ch = 'A'; ch <= 'E'; ch++)
            {
                Console.WriteLine($"[Thread 2] Alphabet: {ch}");
                Thread.Sleep(500); 
            }
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Main Thread Started");

            // Creating thread objects
            Thread t1 = new Thread(PrintNumbers);
            Thread t2 = new Thread(PrintAlphabets);

            // Start both threads
            t1.Start();
            t2.Start();

            // Make main thread wait until both finish
            t1.Join();
            t2.Join();

            Console.WriteLine("Main Thread Completed");
        }
    }
}
