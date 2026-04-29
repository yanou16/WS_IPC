using System;
using System.Threading;

class Program
{
    // Variable partagée entre tous les threads
    static int _nb_thread_in_progress = 0;
    static int _countExclusive_access = 0;
    static object _lock = new object();
    // Méthode exécutée par les threads
    static void FctA(string name)
    {
        int valStart = Interlocked.Increment(ref _nb_thread_in_progress);
        Console.WriteLine("Thread {0} START : {1}", name, valStart);

        Fct_Exclusive_access(name);

        int valEnd = Interlocked.Decrement(ref _nb_thread_in_progress);
        Console.WriteLine("Thread {0} END : {1}", name, valEnd);
    }

    static void Main(string[] args)
    {
        for (int i = 0; i < 300; i++)
        {
            string name = "Thread_" + i;

            Thread t = new Thread(() => FctA(name));
            t.Start();

            Thread.Sleep(10); // petit délai entre les lancements
        }

        Console.ReadLine(); // pour bloquer la console
    }



    static Mutex mutex = new Mutex();

    static void Fct_Exclusive_access(string name)
    {
        mutex.WaitOne();

        try
        {
            Console.WriteLine("Thread {0} entering exclusive zone", name);

            _countExclusive_access++;

            Thread.Sleep(50);

            if (_countExclusive_access > 1)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("ERROR: multiple threads inside exclusive zone !");
                Console.ResetColor();
            }

            Thread.Sleep(50);

            _countExclusive_access--;

            Console.WriteLine("Thread {0} leaving exclusive zone", name);
        }
        finally
        {
            mutex.ReleaseMutex();
        }
    }


}