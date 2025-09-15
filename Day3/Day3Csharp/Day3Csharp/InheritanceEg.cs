using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3Csharp
{
    class Parent
    {
        int parentdata;

        //public Parent()
        //{
        //    parentdata = 100;
        //    Console.WriteLine("This is parent");
        //}
        public Parent(int x)
        {
            parentdata = x;
            Console.WriteLine("heello the value is {0}",x);

        }
    }

    class Derived : Parent
    {
        int dd;
        public Derived(int a) : base(a)
        {
            dd = a;
            Console.WriteLine("This is child and value is {0}",a);

        }
    }
    class InheritanceEg
    {
        static void Main()
        {
            Derived d = new Derived(5);
            Console.Read();

        }
    }
}
