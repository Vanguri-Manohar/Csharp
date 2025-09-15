using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using First_MVC.Controllers;
using First_MVC.Models;
namespace First_MVC
{
    public class DemoController : Controller
    {
        // GET: Demo
        public ActionResult Index()
        {

            return View();
        }

        //1. Normal Method

        public string NormalMethod()
        {
            return "Hi All....";

        }

        //2.View Result
        public ViewResult ViewMethod()
        {
            return View();
        }

        //3. Content Result

        public ContentResult ContentMethod()
        {
            //return Content("Hello All This is Content");

            return Content("<h1 style=color:red;> Good Evening All </h1>", "text/html");
        }

        //4. Empty Result that doesnot show up anything to the user
        [NonAction]
        public EmptyResult Empty()
        {
            int amt = 45000;
            float si = (amt * 3 * 2) / 100;
            return new EmptyResult();
        }

        //5. Redirect 

        public ActionResult RedirectMethod()
        {
            // redirecting to other action methods of same controller

            //return RedirectToAction("ContentMethod");

            // redirecting to other action methods of other controller

            return RedirectToAction("index", "home");
        }

        public JsonResult EmpData()
        {
            Employee emp = new Employee { Name = "Manohar", age = 21 };
            return Json(emp,JsonRequestBehavior.AllowGet);
        }

        //7 . Testing tempdata valies from datacontrollers index action method

        public ActionResult Test_third_Request()
        {
            return View(TempData["stores"]);
        }
    }
}