using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Day10Csharp
{
    class MultiThreadsEg
    {
        static void Main()
        {
            Console.WriteLine("Main Thread started");

            //Thread t1 = new Thread(Method1) { Name = "Thread1" };
            //Thread t2 = new Thread(Method2) { Name = "Thread2" };
            //Thread t3 = new Thread(Method3) { Name = "Thread3" };
            //// to start the threads

            //t1.Start();
            //t2.Start();
            //t3.Start();
            //Console.WriteLine("Main Thread Ending..");

            ThreadStartFunction();

            Console.ReadLine();
        }

        static void Method1()
        {
            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine("Method1......." + i);
            }
        }
        static void Method2()
        {
            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine("Method2......." + i);
                if (i == 3)
                {
                    Console.WriteLine("Branching off to do database operations....");
                    // we will put the thread to sleep for 10sec
                    Thread.Sleep(10000);

                    Console.WriteLine("Database operations Completed");
                }
            }
        }
        static void Method3()
        {
            for (int i = 0; i <= 5; i++)
            {
                Console.WriteLine("Method3......." + i);
            }
        }

        // Creating threadstart delegate object to start a thread
        static void ThreadStartFunction()
        {
            ThreadStart obj = new ThreadStart(Method3);

            Thread t = new Thread(obj);
            t.Start();

            //Multiple ways of instatiating and starting a thread

            //Thread thread1 = new Thread(new ThreadStart(Method3));
            //Thread thread2 = new Thread(delegate () { Method3(); });
            //Thread thread3 = new Thread(() => { Method3(); });
            //Thread thread4 = new Thread(() => Method3());

            //Anonymous method call using thread delegates

            Thread thread5 = new Thread(() =>
              {
                  for(int i = 0; i <= 5; i++)
                  {
                      Console.WriteLine("hi"+ i);
                  }
              });
            thread5.Start();
        }
    }
}
