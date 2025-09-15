using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day14CSharp
{
    class Employee
    {
        public long ID { get; set; }
        public string Name { get; set; }
        public double Salary { get; set; }

        public string Department { get; set; }

      public static(string,double,string)GetEmployeeDetails(long eid)
        {
            string ename = "Manohar";
            double salary = 45000;
            string dname = "ASE";

            return (ename, salary, dname);
        }

    }
    class Deconstruction
    {
        static void Main()
        {
            //1. deconstruction by creating multiple variables
            var Employeedetails = Employee.GetEmployeeDetails(1001);
            var Ename = Employeedetails.Item1;
            var ESalary = Employeedetails.Item2;
            var Edept = Employeedetails.Item3;

            Console.WriteLine($"{Ename},{ESalary} and {Edept}");
            // 2.Explicitly declare the type of each field inside the parenthesis
            (string name, double sal, string dep) = Employee.GetEmployeeDetails(1001);

            //3 using var keyword(type is inferred)

            var (Name, Salary, Dept) = Employee.GetEmployeeDetails(1001);
            Console.WriteLine(Name + " " + Salary+ " "+ Dept);

            // 4 tuple into variables at the calling function

           
            Console.WriteLine(name + " "+sal+"  "+ dep);

            string EmployeeName, DepartmentName;
            double EmpSalary;
            (EmployeeName, EmpSalary, DepartmentName) = Employee.GetEmployeeDetails(1001);

            Console.WriteLine(EmployeeName+ " " + EmpSalary + " "+ DepartmentName );
            Console.ReadLine();
        }
    }
}
