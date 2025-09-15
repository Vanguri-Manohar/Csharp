using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entity_Framework
{
    class Program
    {

        //let us create an instance of the context class

        static InfiniteDBEntities db = new InfiniteDBEntities();
        static employee1 employee = new employee1(); //unchanged state
        static void Main(string[] args)
        {
            Console.WriteLine("----------Entity status---------");

            Console.WriteLine($"State of the newly created Employee : {db.Entry(employee).State}");
       
            employee.empid = 6;
            employee.empname = "vardhan";
            employee.gender = "male";
            employee.deptid = 12;
            employee.salary = 56000;

            Console.WriteLine("******Inserting a row******");

           // AddEmp(employee);
            Console.WriteLine("*****updation****");

            //UpdateEmp();
            Console.WriteLine("******delete*****");
           // DeleteEmp();
            Console.WriteLine("****showall*****");

            ShowAlEmp();
            Console.ReadLine();
        }

        static void AddEmp(employee1 e)
        {
            Console.WriteLine($"Before Insertion,The state of Employee Entity : {db.Entry(e).State}");

            db.employee1.Add(e);  //changes are made only to the dbset(dATATABLE)

            Console.WriteLine($"After Insertion,The state of Employee Entity : {db.Entry(e).State}");

            db.SaveChanges();

        }

        static void UpdateEmp()
        {
            Console.WriteLine("Enter Empid to update:");
            int eid = int.Parse(Console.ReadLine());
            employee = db.employee1.Find(eid);

            if (employee != null)
            {
                Console.WriteLine($"Before Update ,the state is {db.Entry(employee).State}");
                employee.deptid = 5;
                Console.WriteLine($"After Update ,the state is {db.Entry(employee).State}");
                db.SaveChanges();
                Console.WriteLine($"After save changes ,the state is {db.Entry(employee).State}");

            }
            else
            {
                Console.WriteLine("No matching record ");
            }
        }

        static void DeleteEmp()
        {
            Console.WriteLine("Enter empid to delete");
            int eid = int.Parse(Console.ReadLine());
            employee = db.employee1.Find(eid);
            if (employee != null)
            {
                Console.WriteLine($"Before Delete,the state is {db.Entry(employee).State}");
                db.employee1.Remove(employee);
                Console.WriteLine($"After Delete ,the state is {db.Entry(employee).State}");
                db.SaveChanges();
                Console.WriteLine($"After save changes ,the state is {db.Entry(employee).State}");

            }
            else
            {
                Console.WriteLine("No matching record ");
            }
        }

        static void ShowAlEmp()
        {
            /*var empList = db.employee1.ToList();*/
            foreach(var item in db.employee1)
            {
                Console.WriteLine($"{item.empname},{item.deptid},{item.salary}");
            }
            
            
        }

        


    }
}
