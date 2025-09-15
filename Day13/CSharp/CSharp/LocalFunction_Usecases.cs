using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp
{

    class Employee
    {
        public long id { get; set; }
        public string Name { get; set; }


    }
    class LocalFunction_Usecases
    {
       
        Employee emp1 = new Employee()
        {
            id = 101,
            Name = "manohar"
        };
        public Boolean IsInserted;
      


    }
}
