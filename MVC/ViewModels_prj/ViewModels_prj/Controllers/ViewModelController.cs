using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ViewModels_prj.Models;
namespace ViewModels_prj.Controllers
{
    public class ViewModelController : Controller
    {
        // GET: ViewModel
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult EmpAddDetails()
        {
            Employee e = new Employee()
            {
                EID = 101,
                EName = "Manohar",
                Salary = 45000,
                AddressId = 1
            };

            Address addr = new Address()
            {
                AddressId = 1,
                DoorNo = "4,ABC Villa",
                Street="GulliNo 420",
                City="MyCity"
            };

            // create a viewmodel object

            Employee_Address empadd = new Employee_Address()
            {
                employee = e,
                address = addr,
                PageTitle = "Employee Personal Details"
            };

            return View(empadd);
        }
    }
}