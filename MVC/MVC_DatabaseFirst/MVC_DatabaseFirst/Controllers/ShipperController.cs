using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_DatabaseFirst.Models;
namespace MVC_DatabaseFirst.Controllers
{
    public class ShipperController : Controller
    {
        // GET: Shipper
        NorthwindEntities db = new NorthwindEntities();
        public ActionResult Index()
        {
            return View(db.Shippers.ToList());
        }

        [HttpGet]

        public ActionResult Create()
        {
            return View();
        }

        //1 passing data from view to controller using forms collection
        /*  [HttpPost]
          public ActionResult Create(FormCollection frm)
          {
              Shipper s = new Shipper();
              s.ShipperID = Convert.ToInt32(frm["ShipperId"]);
              s.CompanyName = frm["CompanyName"].ToString();
              s.Phone = frm["Phone"].ToString();
              db.Shippers.Add(s);
              db.SaveChanges();
              return RedirectToAction("Index");
          }*/
        //2 passing data from view to controller using parameter collection
        //use same name as the entity
        [HttpPost]
        public ActionResult Create(string CompanyName,string Phone)
        {
            Shipper s = new Shipper();
            s.CompanyName = CompanyName;
            s.Phone = Phone;
            db.Shippers.Add(s);
            db.SaveChanges();
            return RedirectToAction("Index");
        }




        public ActionResult Sp_With_Parameter()
        {
          
            return View(new List<CustOrdersOrders_Result>());
        }

        [HttpPost]
        public ActionResult Sp_With_Parameter(string CustomerID)
        {
            var result = db.CustOrdersOrders(CustomerID).ToList();
            return View(result);
        }




    }
}