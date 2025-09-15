using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DI_Project_2
{//Service class responsible for interacting with the database
 // this can be a dependency object
 // dependency object should always be interface based
    public interface IEmployeeDAL
    {
        List<Employee> GetAllEmployees();
    }
    public class EmployeeDAL:IEmployeeDAL
    {
        //populate some data

        public List<Employee> GetAllEmployees()
        {
            List<Employee> empList = new List<Employee>
            {
                new Employee(){Id=1,Name="Manohar",Department="AIDS"},
                new Employee(){Id=2,Name="Dinesh",Department="CSE"},
                new Employee(){Id=3,Name="Vardhan",Department="ECE"},
            };
            return empList;
        }
     
    }
}
