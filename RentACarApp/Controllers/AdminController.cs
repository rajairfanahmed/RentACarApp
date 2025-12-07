using RentACarApp.Data;
using RentACarApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity; // Include() method ke liye zaroori hai
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RentACarApp.Controllers
{
    public class AdminController : Controller
    {
        private RentACarDbContext db = new RentACarDbContext();

        // --- SECURITY HELPER ---
        private bool IsAdmin()
        {
            return Session["UserId"] != null && Session["UserRole"]?.ToString() == "Admin";
        }

        // 1. DASHBOARD
        public ActionResult Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            ViewBag.TotalRevenue = db.Bookings.Where(b => b.Status == "Confirmed" || b.Status == "Completed").Sum(b => (decimal?)b.TotalAmount) ?? 0;
            ViewBag.PendingRequests = db.Bookings.Count(b => b.Status == "Pending");
            ViewBag.ActiveRentals = db.Bookings.Count(b => b.Status == "Confirmed");
            ViewBag.TotalFleet = db.Cars.Count();

            var recentBookings = db.Bookings.Include(b => b.User).Include(b => b.Car)
                                   .OrderByDescending(b => b.BookingDate)
                                   .Take(5)
                                   .ToList();

            return View(recentBookings);
        }

        // 2. MANAGE FLEET
        public ActionResult ManageFleet()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var cars = db.Cars.ToList();
            return View(cars);
        }

        // 3. ADD CAR
        public ActionResult AddCar()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            return View();
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult AddCar(Car car, HttpPostedFileBase carImage, IEnumerable<HttpPostedFileBase> galleryImages)
        //{
        //    if (!IsAdmin()) return RedirectToAction("Login", "Account");

        //    if (ModelState.IsValid)
        //    {
        //        // 1. Save Main Image (Thumbnail) - Same as before
        //        if (carImage != null && carImage.ContentLength > 0)
        //        {
        //            var ext = Path.GetExtension(carImage.FileName).ToLower();
        //            string fileName = Guid.NewGuid().ToString() + ext;
        //            string path = Path.Combine(Server.MapPath("~/Content/Cars"), fileName);
        //            if (!Directory.Exists(Server.MapPath("~/Content/Cars"))) Directory.CreateDirectory(Server.MapPath("~/Content/Cars"));
        //            carImage.SaveAs(path);
        //            car.ImageUrl = "/Content/Cars/" + fileName;
        //        }
        //        else
        //        {
        //            car.ImageUrl = "https://placehold.co/600x400?text=No+Image";
        //        }

        //        // Save Car First to get ID
        //        db.Cars.Add(car);
        //        db.SaveChanges();

        //        // 2. Save Multiple Gallery Images
        //        if (galleryImages != null && galleryImages.Any())
        //        {
        //            foreach (var file in galleryImages)
        //            {
        //                if (file != null && file.ContentLength > 0)
        //                {
        //                    var ext = Path.GetExtension(file.FileName).ToLower();
        //                    string fileName = Guid.NewGuid() + "_gallery" + ext;
        //                    string path = Path.Combine(Server.MapPath("~/Content/Cars"), fileName);
        //                    file.SaveAs(path);

        //                    var newImg = new CarImage
        //                    {
        //                        CarId = car.Id,
        //                        ImageUrl = "/Content/Cars/" + fileName
        //                    };
        //                    db.CarImages.Add(newImg);
        //                }
        //            }
        //            db.SaveChanges();
        //        }

        //        TempData["Success"] = "New Vehicle added successfully!";
        //        return RedirectToAction("ManageFleet");
        //    }
        //    return View(car);
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCar(Car car, HttpPostedFileBase carImage, IEnumerable<HttpPostedFileBase> galleryImages)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };

                // 1. Save Main Thumbnail
                if (carImage != null && carImage.ContentLength > 0)
                {
                    var ext = Path.GetExtension(carImage.FileName).ToLower();
                    if (!allowedExtensions.Contains(ext))
                    {
                        ViewBag.Error = "Invalid file type. Only JPG, PNG, and WEBP are allowed.";
                        return View(car);
                    }

                    string fileName = Guid.NewGuid().ToString() + ext;
                    string path = Path.Combine(Server.MapPath("~/Content/Cars"), fileName);
                    if (!Directory.Exists(Server.MapPath("~/Content/Cars"))) Directory.CreateDirectory(Server.MapPath("~/Content/Cars"));
                    carImage.SaveAs(path);
                    car.ImageUrl = "/Content/Cars/" + fileName;
                }
                else
                {
                    car.ImageUrl = "https://placehold.co/600x400?text=No+Image";
                }

                // Save Car First to get ID
                db.Cars.Add(car);
                db.SaveChanges();

                // 2. Save Gallery Images
                if (galleryImages != null && galleryImages.Any())
                {
                    foreach (var file in galleryImages)
                    {
                        if (file != null && file.ContentLength > 0)
                        {
                            var ext = Path.GetExtension(file.FileName).ToLower();
                            if (allowedExtensions.Contains(ext)) // Check extension
                            {
                                string fileName = Guid.NewGuid() + "_gallery" + ext;
                                string path = Path.Combine(Server.MapPath("~/Content/Cars"), fileName);
                                file.SaveAs(path);

                                var newImg = new CarImage
                                {
                                    CarId = car.Id,
                                    ImageUrl = "/Content/Cars/" + fileName
                                };
                                db.CarImages.Add(newImg);
                            }
                        }
                    }
                    db.SaveChanges();
                }

                TempData["Success"] = "New Vehicle added successfully!";
                return RedirectToAction("ManageFleet");
            }
            return View(car);
        }

        // 4. EDIT CAR
        public ActionResult EditCar(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var car = db.Cars.Find(id);
            if (car == null) return HttpNotFound();
            return View(car);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditCar(Car car, HttpPostedFileBase carImage)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            if (ModelState.IsValid)
            {
                var existingCar = db.Cars.Find(car.Id);
                if (existingCar == null) return HttpNotFound();

                if (carImage != null && carImage.ContentLength > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".webp" };
                    var fileExtension = Path.GetExtension(carImage.FileName).ToLower();

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ViewBag.Error = "Only JPG, PNG, WEBP allowed.";
                        return View(car);
                    }

                    if (!string.IsNullOrEmpty(existingCar.ImageUrl))
                    {
                        string oldPath = Server.MapPath("~" + existingCar.ImageUrl);
                        if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                    }

                    string fileName = Guid.NewGuid().ToString() + fileExtension;
                    string path = Path.Combine(Server.MapPath("~/Content/Cars"), fileName);
                    carImage.SaveAs(path);
                    existingCar.ImageUrl = "/Content/Cars/" + fileName;
                }

                existingCar.Name = car.Name;
                existingCar.Brand = car.Brand;
                existingCar.Category = car.Category;
                existingCar.DailyRate = car.DailyRate;
                existingCar.ModelYear = car.ModelYear;
                existingCar.Seats = car.Seats;
                existingCar.Transmission = car.Transmission;
                existingCar.FuelType = car.FuelType;
                existingCar.HasAC = car.HasAC;
                existingCar.HasGPS = car.HasGPS;
                existingCar.HasBluetooth = car.HasBluetooth;
                existingCar.HasSunroof = car.HasSunroof;
                existingCar.IsAvailable = car.IsAvailable;

                db.SaveChanges();
                TempData["Success"] = "Vehicle updated successfully!";
                return RedirectToAction("ManageFleet");
            }
            return View(car);
        }

        // 5. DELETE CAR
        public ActionResult DeleteCar(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var car = db.Cars.Find(id);
            if (car != null)
            {
                var activeBooking = db.Bookings.Any(b => b.CarId == id && b.Status == "Confirmed");
                if (activeBooking)
                {
                    TempData["Error"] = "Cannot delete car. It has active bookings.";
                    return RedirectToAction("ManageFleet");
                }

                if (car.ImageUrl != null && System.IO.File.Exists(Server.MapPath("~" + car.ImageUrl)))
                {
                    System.IO.File.Delete(Server.MapPath("~" + car.ImageUrl));
                }

                db.Cars.Remove(car);
                db.SaveChanges();
                TempData["Success"] = "Vehicle deleted successfully.";
            }
            return RedirectToAction("ManageFleet");
        }

        // 6. ALL BOOKINGS
        public ActionResult AllBookings()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var bookings = db.Bookings.Include(b => b.User).Include(b => b.Car)
                             .OrderByDescending(b => b.BookingDate).ToList();
            return View(bookings);
        }

        // 7. BOOKING DETAILS
        public ActionResult BookingDetails(int? id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            if (id == null) return RedirectToAction("AllBookings");

            var booking = db.Bookings.Include(b => b.User).Include(b => b.Car)
                            .FirstOrDefault(b => b.Id == id);

            if (booking == null) return HttpNotFound();
            return View(booking);
        }

        // 8. UPDATE STATUS (With Refund)
        public ActionResult UpdateBookingStatus(int id, string status)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var booking = db.Bookings.Find(id);
            if (booking != null)
            {
                booking.Status = status;

                if (status == "Rejected")
                {
                    if (booking.PaymentStatus == "Paid")
                    {
                        bool isRefundSuccessful = PaymentGateway.ProcessRefund(booking.Id.ToString(), booking.TotalAmount);
                        if (isRefundSuccessful)
                        {
                            booking.PaymentStatus = "Refunded";
                            booking.Status = "Rejected";
                            TempData["Success"] = $"Booking #{id} Rejected. Payment Auto-Refunded.";
                        }
                        else
                        {
                            TempData["Error"] = "Refund failed!";
                            return RedirectToAction("BookingDetails", new { id = id });
                        }
                    }
                    else
                    {
                        booking.Status = "Rejected";
                        TempData["Success"] = $"Booking #{id} Rejected.";
                    }
                }
                else
                {
                    TempData["Success"] = $"Booking #{id} Confirmed.";
                }

                db.SaveChanges();
            }
            return RedirectToAction("AllBookings");
        }

        // 9. COMPLETE BOOKING (RETURN CAR)
        public ActionResult CompleteBooking(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var booking = db.Bookings.Find(id);
            if (booking != null)
            {
                if (booking.Status == "Confirmed")
                {
                    booking.Status = "Completed";
                    db.SaveChanges();
                    TempData["Success"] = $"Booking #{id} marked as Completed. Vehicle returned.";
                }
                else
                {
                    TempData["Error"] = "Only active bookings can be completed.";
                }
            }

            if (Request.UrlReferrer != null)
                return Redirect(Request.UrlReferrer.ToString());

            return RedirectToAction("AllBookings");
        }

        // 10. CUSTOMERS
        public ActionResult Customers()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var customers = db.Users.Include("Documents").Include("Bookings")
                              .Where(u => u.Role == "Customer").ToList();
            return View(customers);
        }

        // 11. CUSTOMER DETAILS
        public ActionResult CustomerDetails(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var user = db.Users.Include("Documents").FirstOrDefault(u => u.Id == id);
            if (user == null) return HttpNotFound();
            return View(user);
        }

        // 12. APPROVE DOCUMENT
        public ActionResult ApproveDocument(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var doc = db.Documents.Find(id);
            if (doc != null)
            {
                doc.Status = "Approved";
                var userId = doc.UserId;
                var allDocs = db.Documents.Where(d => d.UserId == userId).ToList();

                if (allDocs.All(d => d.Status == "Approved") && allDocs.Count > 0)
                {
                    var user = db.Users.Find(userId);
                    if (user != null) user.IsVerified = true;
                }

                db.Configuration.ValidateOnSaveEnabled = false;
                db.SaveChanges();
                db.Configuration.ValidateOnSaveEnabled = true;
            }
            return RedirectToAction("CustomerDetails", new { id = doc.UserId });
        }

        // 13. REJECT DOCUMENT
        public ActionResult RejectDocument(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var doc = db.Documents.Find(id);
            if (doc != null)
            {
                doc.Status = "Rejected";
                var user = db.Users.Find(doc.UserId);
                if (user != null) user.IsVerified = false;

                db.Configuration.ValidateOnSaveEnabled = false;
                db.SaveChanges();
                db.Configuration.ValidateOnSaveEnabled = true;
            }
            return RedirectToAction("CustomerDetails", new { id = doc.UserId });
        }

        // 14. MESSAGES
        public ActionResult Messages()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var messages = db.ContactMessages.OrderByDescending(m => m.SentAt).ToList();
            return View(messages);
        }

        // 15. DELETE MESSAGE
        public ActionResult DeleteMessage(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");
            var msg = db.ContactMessages.Find(id);
            if (msg != null)
            {
                db.ContactMessages.Remove(msg);
                db.SaveChanges();
                TempData["Success"] = "Message deleted successfully.";
            }
            return RedirectToAction("Messages");
        }

        // ============================
        // 16. DELETE CUSTOMER (Safe Mode)
        // ============================
        public ActionResult DeleteCustomer(int id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Account");

            var user = db.Users.Find(id);
            if (user != null)
            {
                // Check 1: Kya user ki koi bookings hain?
                var hasBookings = db.Bookings.Any(b => b.UserId == id);

                if (hasBookings)
                {
                    TempData["Error"] = "Cannot delete user! This customer has booking history. Only inactive accounts can be deleted.";
                    return RedirectToAction("Customers");
                }

                // Check 2: Documents bhi delete karo agar hain
                var docs = db.Documents.Where(d => d.UserId == id).ToList();
                if (docs.Any())
                {
                    db.Documents.RemoveRange(docs);
                }

                // User Delete
                db.Users.Remove(user);
                db.SaveChanges();
                TempData["Success"] = "Customer account deleted successfully.";
            }
            return RedirectToAction("Customers");
        }
    }
}