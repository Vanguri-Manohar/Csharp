using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Web;
using System.Web.Mvc;
using AsyncControllers.Models;

namespace AsyncControllers.Controllers
{
    public class empdatasController : Controller
    {
        private InfiniteDBEntities db = new InfiniteDBEntities();

        // GET: empdatas
        public async Task<ActionResult> Index()
        {
            return View(await db.empdatas.ToListAsync());
        }

        // GET: empdatas/Details/5
        public async Task<ActionResult> Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            empdata empdata = await db.empdatas.FindAsync(id);
            if (empdata == null)
            {
                return HttpNotFound();
            }
            return View(empdata);
        }

        // GET: empdatas/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: empdatas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create([Bind(Include = "Id,Ename,Age,City")] empdata empdata)
        {
            if (ModelState.IsValid)
            {
                db.empdatas.Add(empdata);
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View(empdata);
        }

        // GET: empdatas/Edit/5
        public async Task<ActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            empdata empdata = await db.empdatas.FindAsync(id);
            if (empdata == null)
            {
                return HttpNotFound();
            }
            return View(empdata);
        }

        // POST: empdatas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit([Bind(Include = "Id,Ename,Age,City")] empdata empdata)
        {
            if (ModelState.IsValid)
            {
                db.Entry(empdata).State = EntityState.Modified;
                await db.SaveChangesAsync();
                return RedirectToAction("Index");
            }
            return View(empdata);
        }

        // GET: empdatas/Delete/5
        public async Task<ActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            empdata empdata = await db.empdatas.FindAsync(id);
            if (empdata == null)
            {
                return HttpNotFound();
            }
            return View(empdata);
        }

        // POST: empdatas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            empdata empdata = await db.empdatas.FindAsync(id);
            db.empdatas.Remove(empdata);
            await db.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
