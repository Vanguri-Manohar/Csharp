using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{

    class Box
    {
        public int a;
        public int b;

        public static Box operator +(Box box1, Box box2)
        {
            Box temp = new Box();
            temp.a = box1.a + box2.a;
            temp.b= box1.b + box2.b;
            return temp;
        }
    }
    class Program2
    {
        static void Main()
        {
            Box b1 = new Box();
            b1.a = 5;
            b1.b = 6;
            Box b2= new Box();

            b2.a = 7;
            b2.b = 8;



            Box b3 = new Box();

            b3 = b1 + b2;

            Console.WriteLine($"The overall length is {b3.a},{b3.b}");

            Console.ReadLine();


        }
    }
}
