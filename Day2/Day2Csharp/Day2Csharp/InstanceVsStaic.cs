using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day2Csharp
{
    class InstanceVsStaic
    {
        static void Main()
        {
            accessFunction();
           
           // InstanceVsStaic Is = new InstanceVsStaic();
            //Is.Display();
            Console.ReadLine();

        }

        int mydata; //non static member or instance member
        static int ourdata=15; // static member
        public void Display()
        {
            Console.WriteLine("Hello world");
        }
        public static void accessFunction()
        {
            InstanceVsStaic instobj = new InstanceVsStaic();
            instobj.mydata = 5;
            InstanceVsStaic instobj2 = new InstanceVsStaic();
            instobj2.mydata = 10;
            Console.WriteLine(instobj.mydata + " " + instobj2.mydata);
            Console.WriteLine("the static is {0}",ourdata);

            InstanceVsStaic.ourdata = 200;
            Console.WriteLine("the static is {0}", ourdata);
            StringBuilder sb = new StringBuilder("Hello");
            Console.WriteLine($"sb value is {sb},{sb.GetHashCode()}");
            sb.Append("World");
            Console.WriteLine(sb);



        }

    }
}
