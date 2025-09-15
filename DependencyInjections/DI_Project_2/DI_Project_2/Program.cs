using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DI_Project_2
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1.create an instance of EmployeeBAL
            // and inject the dependecy object as an arugument to the consturctor

            //EmployeeBAL employeeBAL = new EmployeeBAL(new EmployeeDAL());

            //2. Create an instance of the client class

            //EmployeeBAL employeeBAL = new EmployeeBAL();

            //2.1 inject the dependency object using the public property of the client

            // employeeBAL.EmpDataObject = new EmployeeDAL();
            //List<Employee> empList = employeeBAL.SelectAllEmployees();

            EmployeeBAL employeeBAL = new EmployeeBAL();
            List<Employee> empList = employeeBAL.SelectAllEmployees(new EmployeeDAL());

            foreach (Employee e in empList)
            {
                Console.WriteLine($"ID={e.Id},  Name ={e.Name} and Dept={e.Department}");
            }

            Console.ReadLine();
        }
    }
}
