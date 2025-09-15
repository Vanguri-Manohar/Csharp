using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day4Csharp
{
    class products
    {
        public int ProductId { get; }
        public string ProductName { get; set; }
        public double ProductPrice { get; protected set; }
    }

    class Employee
    {
        private string ECode="N.A.";
        private string name = "Unknown";
        public int age{ get; set; }   // automatic implementation of properties

        // dec properties

        public string ecode
        {
            set { ECode = value; }
            get { return ECode;}
            
        }

        public string Name
        {
            set { name = value; }
            get { return name; }
        }

        public override string ToString()
        {
            return  ecode + " "+ Name + " " + age;
        }
    }
    class PropertiesEg
    {
        static void Main()
        {
            Employee emp = new Employee();

            Console.WriteLine(emp.ecode);
            emp.ecode = "E10101";

            emp.Name = "Manohar";
            Console.WriteLine(emp.ecode + " " + emp.Name);

            emp.age += 5;
            Console.WriteLine("The employee details is {0}", emp.ToString()) ;
            Console.ReadLine();
            
        }
    }
}
