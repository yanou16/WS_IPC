using System;
using System.Threading;

class Program
{
    // Variable partagée entre tous les threads
    static int _nb_thread_in_progress = 0;

    // Méthode exécutée par les threads
    static void FctA(string name)
    {
        Console.WriteLine("Thread {0} START : {1}", name, ++_nb_thread_in_progress);

        Thread.Sleep(30);

        Console.WriteLine("Thread {0} END : {1}", name, --_nb_thread_in_progress);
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
}