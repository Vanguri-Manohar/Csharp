using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day5Csharp
{
    interface Iname
    {
        string name { get; set; }
    }

    class Employee : Iname
    {
        public string name { get; set; }
    }

    class Company : Iname
    {
        private string companyname;
        public int age { get; set; } = 21;
        public string name
        {
            get { return companyname; }
            set { companyname = value; }
        }


    }

    
    class Interfacewith_Properties
    {
        static void Main()
        {
            Iname e = new Employee();
            e.name = "Manohar";
            Iname c = new Company();
            c.name = "Infinite";
            Console.WriteLine("This is {0} from {1}",e.name,c.name);

            Company c1 = new Company();
            c1.name = "Infinite";
            c1.age = 21;
            Console.WriteLine("This is {0} from {1}", c1.name, c1.age);
            
            Console.ReadLine();



        }
    }
}
