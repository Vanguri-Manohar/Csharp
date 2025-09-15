using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day9Csharp
{

    public class Demo : IDisposable
    {
        ~Demo()
        {
            Console.WriteLine("Finalized called");
            Console.ReadLine();
        }

        public void Dispose()
        {
            Console.WriteLine("Dispose called");
            //using (GarbageEg gre = new GarbageEg())
            //{

            //};
        }
    }
    class GarbageEg
    {
        static void Main()
        {
            Console.WriteLine("Maximum number of generations {0}",GC.MaxGeneration);
            GarbageEg ge = new GarbageEg();
            Console.WriteLine("The generation is {0}",GC.GetGeneration(ge));
            Console.WriteLine("The total memoy {0}",GC.GetTotalMemory(false));
            Console.WriteLine("------------------");
            ge = null;
            GC.Collect(0);
            //Console.WriteLine("The generation is {0}", GC.GetGeneration(ge));
            //Console.WriteLine("The total memoy {0}", GC.GetTotalMemory(false));
            Demo demo = new Demo();
            demo.Dispose();
            Console.ReadLine();
        }

        //public void usageofusingblock()
        //{
        //    using(Gar)
        //}
    }
}
