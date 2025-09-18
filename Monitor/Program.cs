using System;
using System.Threading;

class MonitorDeadlockDemo
{
    private static readonly object resource1 = new object();
    private static readonly object resource2 = new object();

    static void Main()
    {
        Thread t1 = new Thread(Task1);
        Thread t2 = new Thread(Task2);

        t1.Start();
        t2.Start();

        t1.Join();
        t2.Join();
    }

    static void Task1()
    {
        Monitor.Enter(resource1);
        Console.WriteLine("Task1: locked resource 1");
        Thread.Sleep(100);

        Monitor.Enter(resource2);
        Console.WriteLine("Task1: locked resource 2");

        Monitor.Exit(resource2);
        Monitor.Exit(resource1);
    }

    static void Task2()
    {
        Monitor.Enter(resource2);
        Console.WriteLine("Task2: locked resource 2");
        Thread.Sleep(100);

        Monitor.Enter(resource1);
        Console.WriteLine("Task2: locked resource 1");

        Monitor.Exit(resource1);
        Monitor.Exit(resource2);
    }
}