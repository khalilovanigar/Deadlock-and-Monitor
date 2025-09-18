using System;
using System.Threading;


 class Program
{
    static object lock1 = new object();
    static object lock2 = new object();

    static void Main(string[] args)
    {
        Thread thread1 = new Thread(ExecuteThread1);
        Thread thread2 = new Thread(ExecuteThread2);

        thread1.Start();
        thread2.Start();

        thread1.Join();
        thread2.Join();

        Console.WriteLine("Main program has finished.");
    }

    static void ExecuteThread1()
    {
        lock (lock1)
        {
            Console.WriteLine("Thread 1: Holding lock1...");
            Thread.Sleep(100);

            Console.WriteLine("Thread 1: Waiting for lock2...");
            lock (lock2)
            {
                Console.WriteLine("Thread 1: Acquired lock2!");
            }
        }
    }

    static void ExecuteThread2()
    {
        lock (lock2)
        {
            Console.WriteLine("Thread 2: Holding lock2...");
            Thread.Sleep(100);

            Console.WriteLine("Thread 2: Waiting for lock1...");
            lock (lock1)
            {
                Console.WriteLine("Thread 2: Acquired lock1!");
            }
        }
    }
}