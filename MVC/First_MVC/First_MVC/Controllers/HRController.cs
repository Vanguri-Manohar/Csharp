using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using First_MVC.Models;
namespace First_MVC.Controllers
{
    public class HRController : Controller
    {
        // GET: HR
        public ActionResult Index()
        {
            return View();
        }

        //1. Binding a model object to the view

        public ActionResult DisplayEmployee()
        {
            Employee e = new Employee() { Name = "Rahul", age = 23 };
            return View(e);

        }
        //2 . Binding a collection model object to the view 
        public ActionResult EmployeeList()
        {
            List<Employee> emplist = new List<Employee>()
            {
                new Employee{Name="Rama",age=40},
                 new Employee{Name="Sita",age=30},
                  new Employee{Name="Lakshman",age=20},
            };
            return View(emplist);
        }

        //3. calling another view and passing the model object


    }
}