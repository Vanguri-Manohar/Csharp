using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_DatabaseFirst.Models;

namespace MVC_DatabaseFirst.Controllers
{
    public class CategoryController : Controller
    {
        NorthwindEntities db = new NorthwindEntities();
        //1. The below action method uses scafolded view template

        // GET: Category
        public ActionResult Index()
        {
            List<Category> catlist = db.Categories.ToList();
            return View(catlist);
        }

        //2. The below action method doesnot use scafolded view 
        public ActionResult GetCategoryDetails()
        {
            List<Category> catlist = db.Categories.ToList();
            return View(catlist);
        }
        [HttpGet]
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost,ActionName("Create")]// we can give any name
        public ActionResult Createpost(Category c) //passing a model object from the view to the controller
        {
            db.Categories.Add(c);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        //4 delete a category

        public ActionResult Delete(int Id)
        {
            Category cat = db.Categories.Find(Id);
            return View(cat);
        }
        [HttpPost,ActionName("Delete")]

        public ActionResult DeleteCategory(int Id)
        {
            Category c = db.Categories.Find(Id);
            db.Categories.Remove(c);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        //5 edit a category
        [HttpGet]
        public ActionResult Edit(int Id)
        {
            Category c = db.Categories.Find(Id);
            return View(c);
        }
        [HttpPost]
        public ActionResult Edit(Category cat)
        {
            Category c = db.Categories.Find(cat.CategoryID);
            c.CategoryName = cat.CategoryName;
            c.Description = cat.Description;
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Details(int Id)
        {
            Category c = db.Categories.Find(Id);
            return View(c);
        }
    }
}