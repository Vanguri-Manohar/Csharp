using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day6Csharp
{
    class Employee
    {
        public string EmpName { get; set; }

        public int rating { get; set; }

        SortedList<int, string> ranking = new SortedList<int, string>();
        internal void AddEmployee(Employee employee)
        {
            ranking.Add(employee.rating, employee.EmpName);
        }

        internal void DisplayEmployeeRating()
        {
            foreach(var item in ranking)
            {
                Console.WriteLine($"{item.Key}  {item.Value}");
            }
        }
    }
    class SortedList
    {

        static void Main()
        {
            Employee employee = new Employee();

            employee.AddEmployee(new Employee { EmpName = "Mano", rating = 1 });
            employee.AddEmployee(new Employee { EmpName = "Mano", rating = 2 });
            employee.AddEmployee(new Employee { EmpName = "Mano", rating = 3 });
            employee.AddEmployee(new Employee { EmpName = "Mano", rating = 5 });

            employee.DisplayEmployeeRating();

            Console.ReadLine();


        }
    }
}
