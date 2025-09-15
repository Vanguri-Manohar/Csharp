using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4Csharp
{
    class OverloadingEg
    {
        public int add (int x,int y) { return 0; }
        public float add(int x,float y) { return 1.1f; }

        public static void Swap(int number1, int number2)
        {
            number1 = number1 + number2;
            number2 = number1 - number1;
            number1 = number1 - number2;
            Console.WriteLine("Swapping of 2 numbers number1= + " + number1+ "number2=" + number2);
        }

        public static void Swap(char x, char y)
        {
            char temp = ' ';
            temp = x;
            x=y;
            y = temp;
            Console.WriteLine("Swapping of 2 numbers number1= + " + x + "number2=" + y);
        }
    }

    class OverLoadingCheck
    {
        static void Main()
        {
            OverloadingEg oeg = new OverloadingEg();
            Console.WriteLine(oeg.add(5,5));   // goto line 11
            Console.WriteLine(oeg.add(1,1.1f)); // goto line 12
            OverloadingEg.Swap('a', 'b');
            Console.ReadLine();

        }
    }

}
