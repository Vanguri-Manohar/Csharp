using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4Csharp
{

    class Box
    {
       public int length;
       public int breadth;

        public static Box operator +(Box box1,Box box2)
        {
            Box temp = new Box();
            temp.length = box1.length+box2.length;
            temp.breadth = box1.breadth + box2.breadth;
            return temp;
        }
        public static Box operator ++(Box b1)
        {
            //Box Temp1 = new Box();
            //b1.length += 1;
            //b1.breadth += 1;

            //Temp1.length=b1.length;
            //Temp1.breadth = b1.breadth;
            //return Temp1;
            b1.length++;
            b1.breadth++;
            return b1;

        }

    }
    class OperatorOverloading
    {
        static void Main()
        {
            Box b1 = new Box();
            b1.length = 10;
            b1.breadth = 5;
            Box b2 = new Box();

            b2.length = 12;
            b2.breadth = 11;

            Box b3= new Box();
            b3 = b1 + b2; // goto line no 15

            Console.WriteLine($"The over all length is {b3.length} and breadth is {b3.breadth}");

            b3++;

            Console.WriteLine($"The over all length is {b3.length} and breadth is {b3.breadth}");
            Console.ReadLine();


        }
    }
}
