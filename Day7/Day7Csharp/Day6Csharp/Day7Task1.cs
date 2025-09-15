using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{

    class Employee1
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public string Department { get; set; }

        public double salary { get; set; }
        List<Employee1> employeesList = new List<Employee1>();
        internal void AddEmployee(Employee1 e)
        {
            employeesList.Add(e);
        }

        internal void DisplayEmployees()
        {
            foreach(var x in employeesList)
            {
                Console.WriteLine(x.EmployeeId + " " + x.EmployeeName + " " + x.Department + " "+ x.salary);
            }
        }

        internal List<Employee1> GetEmployeeById(int id)
        {
            List<Employee1> employees = new List<Employee1>();
            foreach(var x in employeesList )
            {
                if (x.EmployeeId == id)
                {
                    employees.Add(x);
                }
            }

            return employees;
        }

        internal void UpdateEmployee(int id,string name,string dept,double salary)
        {
            foreach(var emp in employeesList)
            {
                if (emp.EmployeeId == id)
                {
                    emp.EmployeeName = name;
                    emp.Department = dept;
                    emp.salary = salary;
                }
            }

        }


        internal bool DeleteEmployee(int id)
        {
            for (int i = 0; i < employeesList.Count; i++)
            {
                if (employeesList[i].EmployeeId == id)
                {
                    employeesList.RemoveAt(i);
                    return true; // Deletion successful
                }
            }
            return false; 
        }

    }
    class Day7Task1
    {
        static void Main()
        {
            Employee1 employee = new Employee1();
            
           
            employee.AddEmployee(new Employee1 { EmployeeId=1,EmployeeName="Manohar",Department="Aids",salary=100000});
            employee.AddEmployee(new Employee1 { EmployeeId = 2, EmployeeName = "Rishi", Department = "cse", salary = 900000 });
            employee.AddEmployee(new Employee1 { EmployeeId = 3, EmployeeName = "kiran", Department = "ece", salary = 800000 });
            employee.AddEmployee(new Employee1 { EmployeeId = 4, EmployeeName = "balu", Department = "eee", salary = 700000 });

            //List<Employee1> employeedata = employee.DisplayEmployees();
            employee.DisplayEmployees();

            //foreach(var x in employeedata)
            //{
            //    Console.WriteLine($"ID: {x.EmployeeId}, Name: {x.EmployeeName}, Course: {x.Department}, Marks: {x.salary}");
            //}


            Console.WriteLine("--------------------------------------------------------------------------");
            //List<Employee1> employeeupdate = employee.UpdateEmployee(1, "VSSManohar", "AIDS2", 870000);
            employee.UpdateEmployee(1, "VSSManohar", "AIDS2", 870000);
            employee.DisplayEmployees();
            //foreach (var x in employeeupdate)
            //{
            //    Console.WriteLine($"ID: {x.EmployeeId}, Name: {x.EmployeeName}, Course: {x.Department}, Marks: {x.salary}");
            //}


            Console.WriteLine("-----------------------------------------------------------");

            Console.WriteLine(employee.DeleteEmployee(1));

            //foreach (var x in employeedata)
            //{
            //    Console.WriteLine($"ID: {x.EmployeeId}, Name: {x.EmployeeName}, Course: {x.Department}, Marks: {x.salary}");
            //}
            employee.DisplayEmployees();

            Console.WriteLine("------------------------------------------------");

            List<Employee1> itsEmployees = employee.GetEmployeeById(4);

            foreach(var x in itsEmployees)
            {
                Console.WriteLine($"ID: {x.EmployeeId}, Name: {x.EmployeeName}, Course: {x.Department}, Marks: {x.salary}");

            }

            Console.ReadLine();
        }
    }
}
