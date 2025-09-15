using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Day11CSharp
{
    class Program
    {
        static void Main(string[] args)
        {
            // using thread pool
            //for(int i = 0; i < 10; i++)
            //{
            //    ThreadPool.QueueUserWorkItem(new WaitCallback(MyMethod));

            //}

            //without using Thread pool

            for(int i = 0; i < 10; i++)
            {
                Thread t = new Thread(MyMethod) { Name="Thread"+i};
                t.Start();      
            }
            Console.ReadLine();
        }

        public static void MyMethod(object obj)
        {
            Thread thread = Thread.CurrentThread;
            string message = $"Backgrund:{thread.IsBackground}, Is it from pool:" +
                $"{thread.IsThreadPoolThread},and thread id is {thread.ManagedThreadId}";
            Console.WriteLine(message);
        }
    }
}
