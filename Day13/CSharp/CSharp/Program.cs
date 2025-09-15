using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 10, b = 5;
            int sum = Sum(a, b);
            int diff = Diff(a, b);
            Console.WriteLine($"The Sum of {a} and {b} is {sum}");
            Console.WriteLine($"The Sum of {a} and {b} is {diff}");

            // local function

            int Sum(int x,int y)
            {
                x=x+a;   
                y = y + b; // can access variables of enclosing type
                return x + y;
            }

            int Diff(int x,int y)
            {
                return x - y;
            }

            Console.WriteLine("Press any key to exit..");
            Console.Read();
            
        }
    }
}
