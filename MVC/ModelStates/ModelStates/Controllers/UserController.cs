using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ModelStates.Models;
namespace ModelStates.Controllers
{
    public class UserController : Controller
    {
        // GET: User
        public ActionResult Index()
        {
            return View();
        }
        //1. If validation succeeds

        public ActionResult UserStatus()
        {
            ViewBag.Status = "Validation Successfull";
            return View();
        }
        //2.Add User
        [HttpGet]
        public ActionResult AddUser()
        {
            User user = new User();
            return View(user);
        }
        [HttpPost]
        public ActionResult AddUser(User user)
        {
            if (string.IsNullOrEmpty(user.Lname))
            {
                ModelState.AddModelError("Lname", "Please Enter Last Name also..");
            }
            if (user.age < 21 || user.age>45) 
            {
                ModelState.AddModelError("age", "Age only b/w 21 and 45 ");
            }
            if (!ModelState.IsValid)
            {
                return View(user);
            }
            else
            {
                TempData["lastname"] = user.Lname;
                TempData["age"] = user.age;
                TempData.Keep();
                return RedirectToAction("UserStatus");

            }
        }
    }
}