using System;
using System.Threading;

class Program
{
    static int _nb_thread_in_progress = 0;
    static int _countExclusive_access = 0;

    static SemaphoreSlim _semaphore = new SemaphoreSlim(3);

    static CountdownEvent _countdown = new CountdownEvent(300);

    static void FctA(string name)
    {
        int valStart = Interlocked.Increment(ref _nb_thread_in_progress);
        Console.WriteLine("Thread {0} START : {1}", name, valStart);

        Fct_Exclusive_access(name);

        int valEnd = Interlocked.Decrement(ref _nb_thread_in_progress);
        Console.WriteLine("Thread {0} END : {1}", name, valEnd);

        _countdown.Signal(); // 👈 IMPORTANT : signal fin thread
    }

    static void Main(string[] args)
    {
        for (int i = 0; i < 300; i++)
        {
            string name = "Thread_" + i;

            Thread t = new Thread(() => FctA(name));
            t.Start();

            Thread.Sleep(10);
        }

        _countdown.Wait(); // 👈 attend que tous les threads finissent

        Console.WriteLine("ALL THREADS FINISHED");
    }

    static void Fct_Exclusive_access(string name)
    {
        if (!_semaphore.Wait(200))
        {
            Console.WriteLine("Thread {0} timeout -> skip execution", name);
            return;
        }

        try
        {
            Console.WriteLine("Thread {0} entering cohort zone", name);

            Interlocked.Increment(ref _countExclusive_access);

            Thread.Sleep(50);

            if (_countExclusive_access > 3)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: more than 3 threads inside !");
                Console.ResetColor();
            }

            Thread.Sleep(50);

            Interlocked.Decrement(ref _countExclusive_access);

            Console.WriteLine("Thread {0} leaving cohort zone", name);
        }
        finally
        {
            _semaphore.Release();
        }
    }
}