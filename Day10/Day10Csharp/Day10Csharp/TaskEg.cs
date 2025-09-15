using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day10Csharp
{
    class TaskEg
    {
        static async Task Main()
        {
            Console.WriteLine("Starting Async Operations");
            await AnotherAsyncOperaion();
            Console.WriteLine("Async Operations Completed");
        }

        static async Task AnotherAsyncOperaion()
        {
            await Task.Delay(2000);
            Console.WriteLine("Operation in Progress");
        }
    }
}
