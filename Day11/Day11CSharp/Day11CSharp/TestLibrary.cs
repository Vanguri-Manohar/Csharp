using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryClass;
using LibClassEx1;

namespace Day11CSharp
{
    class TestLibrary
    {
       static void Main()
        {
            LibClass lc = new LibClass();
            Console.WriteLine(lc.Greetings());
            Console.WriteLine(lc.CaluclateSalary(22223.5f));
            Console.WriteLine(lc.Add2Nos(10,20));
            Console.WriteLine(lc.message());
            TestLibrary tl = new TestLibrary();
            tl.TestFunc();
            Console.ReadLine();
        }


    }
}
