using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace First_MVC.Controllers
{
    public class DataController : Controller
    {
        // GET: Data
        public ActionResult Index()
        {
            /* // 1. Passing an object to the view that will be used as a model
             ViewBag.MyData = "Flower Index";
             List<string> flowers = new List<string>
             {
                 "Roses","Lillies","Jasmine","Marigolds"
             };
             return View(flowers);*/

            //2 . trying to access tempdata of earlier req

            List<string> st;
            st = TempData["stores"] as List<string>;
            //return View(st);
            TempData.Keep();
            return RedirectToAction("Test_third_Request", "Demo");
        }

        //2. Checking if the viewbag can pass on the information to further requests

        public ActionResult TestDataTransfer()
        {
            ViewBag.Data1 = "Data one";
            ViewData["Data2"] = "Data Two";
            return View();
            //return RedirectToAction("Index");
        }

        //3 . passing data thru viewbag and view data

        public ActionResult OfficeRules()
        {
            List<string> rules = new List<string>()
            {
                "Be on Time","Carry your Id Card"," Avoid T-Shirts",
                "Complete work on time"
            };
            //1. transfer data using View bag
            ViewBag.OfficeRules = rules;

            //2. transfer data thru View Data

            ViewData["followrules"] = rules;
            return View();
        }

        // 4. with tempdata 

        public ActionResult FirstTempRequest()
        {
            List<string> stat = new List<string>()
            {
                "Pens","pencils","Notebooks","markers"
            };

            TempData["stores"] = stat;

            //return View();

            //2.
            return RedirectToAction("SecondTempRequest");
        }

        public ActionResult SecondTempRequest()
        {/*
            List<string> stnlist;
            stnlist = TempData["stores"] as List<string>;
            return View(stnlist);*/
            return RedirectToAction("Index");


        }
    }
}