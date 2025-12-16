using System;
using System.Collections.Generic;
using System.Threading;

class SafeCounter
{
    private int value = 0;
    private object locker = new object();

    public void Increment()
    {
        lock (locker)
        {
            value++;
        }
    }

    public int GetValue()
    {
        return value;
    }
}

class WorkQueue
{
    private Queue<string> tasks = new Queue<string>();
    private object locker = new object();

    public void AddTask(string task)
    {
        lock (locker)
        {
            tasks.Enqueue(task);
        }
    }

    public void ProcessTasks()
    {
        while (true)
        {
            string task = null;

            lock (locker)
            {
                if (tasks.Count > 0)
                {
                    task = tasks.Dequeue();
                }
            }

            if (task == null)
            {
                return;
            }

            Console.WriteLine("Processing: " + task);
            Thread.Sleep(100);
        }
    }
}

class LazyCache
{
    private Dictionary<int, long> cache = new Dictionary<int, long>();
    private object locker = new object();

    public long GetFactorial(int n)
    {
        lock (locker)
        {
            if (cache.ContainsKey(n))
            {
                return cache[n];
            }

            long result = 1;

            for (int i = 1; i <= n; i++)
            {
                result *= i;
            }

            cache[n] = result;
            return result;
        }
    }
}

class Program
{
    static void Main()
    {
        SafeCounter counter = new SafeCounter();
        Thread[] threads = new Thread[10];

        for (int i = 0; i < 10; i++)
        {
            threads[i] = new Thread(() =>
            {
                for (int j = 0; j < 1000; j++)
                {
                    counter.Increment();
                }
            });

            threads[i].Start();
        }

        foreach (Thread t in threads)
        {
            t.Join();
        }

        Console.WriteLine("Counter value: " + counter.GetValue());

        WorkQueue queue = new WorkQueue();
        queue.AddTask("Task 1");
        queue.AddTask("Task 2");
        queue.AddTask("Task 3");

        Thread w1 = new Thread(queue.ProcessTasks);
        Thread w2 = new Thread(queue.ProcessTasks);

        w1.Start();
        w2.Start();

        w1.Join();
        w2.Join();

        LazyCache cache = new LazyCache();

        Console.WriteLine("5! = " + cache.GetFactorial(5));
        Console.WriteLine("6! = " + cache.GetFactorial(6));
        Console.WriteLine("5! again = " + cache.GetFactorial(5));
    }
}