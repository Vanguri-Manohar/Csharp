using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day11CSharp
{
    class ABC
    {
        public static void Print()
        {
            Console.WriteLine("Print Test");
        }
    } 

    class EasyExtension : ABC
    {
        public void Method1()
        {
            Console.WriteLine("Method1.....");
        }
        public void Method2()
        {
            Console.WriteLine("Method2.....");
        }
        public void Method3()
        {
            Console.WriteLine("Method3.....");
        }
    }

    static class doubleEasyExt
    {
        public static void Method4(this EasyExtension ee)
        {
            Console.WriteLine("method 4 ..");
        }

        public static void Method5(this EasyExtension ee, string s)
        {
            Console.WriteLine(s);
        }
        public static void TestFunc(this TestLibrary tl)
        {
            Console.WriteLine("Hello");
        }
    }

    class TestExtension
    {
        static void Main()
        {
            EasyExtension e = new EasyExtension();
            e.Method1();
            e.Method2();
            e.Method3();
            e.Method4();
            e.Method5("manohar");
            EasyExtension.Print();
            TestLibrary t = new TestLibrary();
            
            Console.ReadLine();
        }
    }
}
