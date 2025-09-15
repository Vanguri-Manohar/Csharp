using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Day11CSharp
{
    class ThreadSync
    {

        static void Mainx()
        {   //sync using joins
            //Thread t1 = new Thread(Func1);
            //t1.Start();
            //Thread t2 = new Thread(Func2);
            //t2.Start();
            //t1.Join();
            //t2.Join();

            // sync using locks

            ThreadSync threadSync = new ThreadSync();
            Console.WriteLine("Threading using locks");

            Thread t1 = new Thread(new ThreadStart(threadSync.DisplayNumbers));
            t1.Name = "Thread1";
            Thread t2 = new Thread(new ThreadStart(threadSync.DisplayNumbers));
            t2.Name = "Thread2";
            t1.Start();
            t2.Start();
            Console.ReadLine();
        }

        static void Func1()
        {
            Console.WriteLine("Thread 2 executed");
        }
        static void Func2()
        {
            Console.WriteLine("Thread 1 executed");
        }

        //sync using locks

        public void DisplayNumbers()
        {
            lock (this)
            {
                for (int i = 0; i <= 5; i++)
                {
                    Thread.Sleep(100);
                    Console.WriteLine("i={0}and {1}", i,Thread.CurrentThread.Name);
                }
            }
        }
    }
}
