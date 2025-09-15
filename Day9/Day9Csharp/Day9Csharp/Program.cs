using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day9Csharp
{
    public delegate  int Calc(int x);
    class Program
    {
        static int p;

        public int Square(int x)
        {
            p = x * x;
            return p;
        }

        public int Triple(int q)
        {
            p = q * q * q;
            return p;
        }
        
        static void Main(string[] args)
        {
            Program prog = new Program();
            Calc cd = new Calc(prog.Square);
           // cd += prog.Triple;
            int result = cd(5);

            cd = new Calc(prog.Triple);
            Console.WriteLine(cd(5));

            Console.ReadLine();



        }
    }
}
