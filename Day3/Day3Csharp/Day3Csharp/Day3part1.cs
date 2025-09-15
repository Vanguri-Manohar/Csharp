using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day3Csharp
{

    class Employee
    {
         int Empid;
         string Empname;
         DateTime DOJ;
         double salary;

        //constructor 1
        public Employee()
        {
            Empid = 1;
            Empname = "Manohar";
            DOJ = Convert.ToDateTime("05/06/2025");
            salary = 35000;
        }
        // constructor 2
        public Employee(int empId,string ename)
        {
            Empid = empId;
            Empname = ename;
        }

        //constructor 3

        public Employee(int Empid,string Empname, DateTime DOJ,double Salary)
        {
            this.Empid = Empid;
            this.Empname = Empname;
            this.DOJ = DOJ;
            this.salary = salary;

        }

        //destructor
        ~ Employee()
        {
            Console.WriteLine("Bye from employee");
            Console.Read();
        }

        public void ShowEmployee()
        {
           
            Console.WriteLine($"{Empid},{Empname},{DOJ} and {salary}");
        }
    }
    class Day3part1
    {
        static void Main()
        {
            Employee employee = new Employee();
            employee.ShowEmployee();

            Employee employee2 = new Employee(100,"Manu");

            employee2.ShowEmployee();

            Employee employee3 = new Employee(101, "Dinesh",Convert.ToDateTime("06/02/2025"),35000);

            employee3.ShowEmployee();


            Console.Read();
            
        }
    }
}
