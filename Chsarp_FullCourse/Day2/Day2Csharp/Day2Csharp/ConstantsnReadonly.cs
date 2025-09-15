using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Csharp
{
    class ConstantsnReadonly
    {
        public static void Main()
        {
            Console.WriteLine(ConstantsnReadonly.st);
            ConstantsnReadonly.st = 50;
            Console.WriteLine(ConstantsnReadonly.st);
            //ConstantsnReadonly.PI = 16;//cannot change const type

            ConstantsnReadonly cro = new ConstantsnReadonly();
            Console.WriteLine(cro.f);
            cro.f = 25.45f;
            Console.WriteLine(cro.f);
            Console.WriteLine(cro.myvar + " " + cro.myvar1);
            Console.ReadLine(); 


        }
        public readonly int myvar = 5; // assigning the value to readonly at the time of dec
        public readonly int myvar1;

        //non static
        public float f = 10.5f;

        static public int st = 50;

        //const field

        public const float PI = 3.14f;
        // value has to be assigned at the time of decl
        ConstantsnReadonly()

        {
            Console.WriteLine(myvar + " " + myvar1 );
            myvar = 50;
            myvar1 = 80;

        }

    }
}
