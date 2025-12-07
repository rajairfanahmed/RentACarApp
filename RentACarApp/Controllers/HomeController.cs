using RentACarApp.Data;
using RentACarApp.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace RentACarApp.Controllers
{
    public class HomeController : Controller
    {
        private RentACarDbContext db = new RentACarDbContext();

        public ActionResult Index()
        {
            // Fetch top 3 available cars for the homepage
            var featuredCars = db.Cars.Where(c => c.IsAvailable == true).Take(3).ToList();
            return View(featuredCars);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        // POST: Save Contact Message
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                model.SentAt = DateTime.Now;
                db.ContactMessages.Add(model);
                db.SaveChanges();

                TempData["Success"] = "Thank you! Your message has been sent. We will contact you soon.";
                return RedirectToAction("Contact");
            }

            return View(model);
        }
    }
}