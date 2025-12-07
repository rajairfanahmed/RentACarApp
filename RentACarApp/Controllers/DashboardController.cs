//using RentACarApp.Data;
//using RentACarApp.Models;
//using System;
//using System.Collections.Generic;
//using System.Data.Entity;
//using System.IO;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

//namespace RentACarApp.Controllers
//{
//    public class DashboardController : Controller
//    {
//        private RentACarDbContext db = new RentACarDbContext();

//        public ActionResult Index()
//        {
//            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
//            if (Session["UserRole"]?.ToString() == "Admin") return RedirectToAction("Index", "Admin");

//            int userId = (int)Session["UserId"];
//            var myBookings = db.Bookings.Include(b => b.Car).Where(b => b.UserId == userId).OrderByDescending(b => b.BookingDate).ToList();
//            return View(myBookings);
//        }

//        public ActionResult IdentityVerification()
//        {
//            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
//            int userId = (int)Session["UserId"];
//            var existingDocs = db.Documents.Where(d => d.UserId == userId).ToList();
//            ViewBag.ExistingDocs = existingDocs;
//            return View();
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult IdentityVerification(HttpPostedFileBase cnicFront, HttpPostedFileBase cnicBack, HttpPostedFileBase licenseFront)
//        {
//            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

//            int userId = (int)Session["UserId"];
//            bool uploadSuccess = false;

//            // Helper Function
//            void SaveDocument(HttpPostedFileBase file, string docType)
//            {
//                if (file != null && file.ContentLength > 0)
//                {
//                    var existingDoc = db.Documents.FirstOrDefault(d => d.UserId == userId && d.DocumentType == docType);
//                    if (existingDoc != null) db.Documents.Remove(existingDoc);

//                    string ext = Path.GetExtension(file.FileName).ToLower();
//                    string fileName = $"{userId}_{docType}_{Guid.NewGuid()}{ext}";
//                    string path = Path.Combine(Server.MapPath("~/Content/Documents"), fileName);

//                    if (!Directory.Exists(Server.MapPath("~/Content/Documents"))) Directory.CreateDirectory(Server.MapPath("~/Content/Documents"));

//                    file.SaveAs(path);

//                    db.Documents.Add(new Document { UserId = userId, DocumentType = docType, ImagePath = "/Content/Documents/" + fileName, Status = "Pending", UploadedAt = DateTime.Now });
//                    uploadSuccess = true;
//                }
//            }

//            try
//            {
//                // Ensure exact spelling matches view input names
//                SaveDocument(cnicFront, "CNIC_Front");
//                SaveDocument(cnicBack, "CNIC_Back");
//                SaveDocument(licenseFront, "License_Front"); // This should now work if view input name is 'licenseFront'

//                if (uploadSuccess)
//                {
//                    db.SaveChanges();
//                    TempData["Success"] = "Documents uploaded successfully!";
//                }
//                else { TempData["Error"] = "Please select documents to upload."; }
//            }
//            catch (Exception ex) { TempData["Error"] = "Error: " + ex.Message; }

//            return RedirectToAction("IdentityVerification");
//        }

//        public ActionResult BillingHistory()
//        {
//            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
//            int userId = (int)Session["UserId"];
//            // Fixed: Include Completed bookings in invoices
//            var invoices = db.Bookings.Include(b => b.Car).Where(b => b.UserId == userId && (b.Status == "Confirmed" || b.Status == "Completed")).OrderByDescending(b => b.BookingDate).ToList();
//            return View(invoices);
//        }

//        public ActionResult DownloadInvoice(int id)
//        {
//            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
//            var booking = db.Bookings.Include(b => b.Car).Include(b => b.User).FirstOrDefault(b => b.Id == id);
//            if (booking == null || booking.UserId != (int)Session["UserId"]) return HttpNotFound();
//            return View("Invoice", booking);
//        }

//        public ActionResult BookingDetails(int? id)
//        {
//            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
//            if (id == null) return RedirectToAction("Index");
//            var booking = db.Bookings.Include(b => b.Car).FirstOrDefault(b => b.Id == id);
//            if (booking == null || booking.UserId != (int)Session["UserId"]) return HttpNotFound();
//            return View(booking);
//        }

//        public ActionResult UserProfile()
//        {
//            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
//            return View(db.Users.Find((int)Session["UserId"]));
//        }

//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public ActionResult UpdateUserProfile(User model, string NewPassword, HttpPostedFileBase profileImage)
//        {
//            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
//            var user = db.Users.Find(Session["UserId"]);
//            if (user != null)
//            {
//                user.FullName = model.FullName; user.Phone = model.Phone; user.City = model.City;
//                if (!string.IsNullOrEmpty(NewPassword)) { if (NewPassword.Length < 6) return RedirectToAction("UserProfile"); user.Password = NewPassword; }
//                if (profileImage != null && profileImage.ContentLength > 0)
//                {
//                    string ext = Path.GetExtension(profileImage.FileName).ToLower();
//                    string fileName = "User_" + user.Id + "_" + Guid.NewGuid() + ext;
//                    profileImage.SaveAs(Path.Combine(Server.MapPath("~/Content/Users"), fileName));
//                    user.ProfileImageUrl = "/Content/Users/" + fileName;
//                    Session["UserImage"] = user.ProfileImageUrl;
//                }
//                db.Configuration.ValidateOnSaveEnabled = false; db.SaveChanges(); db.Configuration.ValidateOnSaveEnabled = true;
//                Session["UserName"] = user.FullName;
//            }
//            return RedirectToAction("UserProfile");
//        }

//        public ActionResult CancelBooking(int id)
//        {
//            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
//            var booking = db.Bookings.Find(id);
//            if (booking != null && booking.UserId == (int)Session["UserId"])
//            {
//                if (booking.Status == "Pending" || booking.Status == "Confirmed")
//                {
//                    if (booking.PaymentStatus == "Paid") booking.PaymentStatus = "Refunded";
//                    booking.Status = "Cancelled";
//                    db.SaveChanges();
//                }
//            }
//            return RedirectToAction("Index");
//        }
//    }
//}


using RentACarApp.Data;
using RentACarApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace RentACarApp.Controllers
{
    public class DashboardController : Controller
    {
        private RentACarDbContext db = new RentACarDbContext();

        // 1. MAIN DASHBOARD
        public ActionResult Index()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            if (Session["UserRole"]?.ToString() == "Admin") return RedirectToAction("Index", "Admin");

            int userId = (int)Session["UserId"];

            // FIX: Fetch User to get latest Verification Status
            var user = db.Users.Find(userId);
            if (user != null)
            {
                Session["IsVerified"] = user.IsVerified;
                Session["UserImage"] = user.ProfileImageUrl;
                Session["UserName"] = user.FullName;
            }

            var myBookings = db.Bookings
                               .Include(b => b.Car)
                               .Where(b => b.UserId == userId)
                               .OrderByDescending(b => b.BookingDate)
                               .ToList();

            return View(myBookings);
        }

        // ... (Keep all other methods exactly as they were) ...

        // 2. IDENTITY VERIFICATION
        public ActionResult IdentityVerification()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            if (Session["UserRole"]?.ToString() == "Admin") return RedirectToAction("Index", "Admin");
            int userId = (int)Session["UserId"];
            var existingDocs = db.Documents.Where(d => d.UserId == userId).ToList();
            ViewBag.ExistingDocs = existingDocs;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IdentityVerification(HttpPostedFileBase cnicFront, HttpPostedFileBase cnicBack, HttpPostedFileBase licenseFront)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            int userId = (int)Session["UserId"];
            bool uploadSuccess = false;
            void SaveDocument(HttpPostedFileBase file, string docType)
            {
                if (file != null && file.ContentLength > 0)
                {
                    var existingDoc = db.Documents.FirstOrDefault(d => d.UserId == userId && d.DocumentType == docType);
                    if (existingDoc != null) db.Documents.Remove(existingDoc);
                    string ext = Path.GetExtension(file.FileName);
                    string fileName = $"{userId}_{docType}_{Guid.NewGuid()}{ext}";
                    string path = Path.Combine(Server.MapPath("~/Content/Documents"), fileName);
                    if (!Directory.Exists(Server.MapPath("~/Content/Documents"))) Directory.CreateDirectory(Server.MapPath("~/Content/Documents"));
                    file.SaveAs(path);
                    db.Documents.Add(new Document { UserId = userId, DocumentType = docType, ImagePath = "/Content/Documents/" + fileName, Status = "Pending", UploadedAt = DateTime.Now });
                    uploadSuccess = true;
                }
            }
            try
            {
                SaveDocument(cnicFront, "CNIC_Front");
                SaveDocument(cnicBack, "CNIC_Back");
                SaveDocument(licenseFront, "License_Front");
                if (uploadSuccess) { db.SaveChanges(); TempData["Success"] = "Documents uploaded successfully!"; }
                else { TempData["Error"] = "Please select documents to upload."; }
            }
            catch (Exception ex) { TempData["Error"] = "Error: " + ex.Message; }
            return RedirectToAction("IdentityVerification");
        }

        public ActionResult BillingHistory()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            int userId = (int)Session["UserId"];
            var invoices = db.Bookings.Include(b => b.Car).Where(b => b.UserId == userId && (b.Status == "Confirmed" || b.Status == "Completed")).OrderByDescending(b => b.BookingDate).ToList();
            return View(invoices);
        }

        public ActionResult DownloadInvoice(int id)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            var booking = db.Bookings.Include(b => b.Car).Include(b => b.User).FirstOrDefault(b => b.Id == id);
            if (booking == null || booking.UserId != (int)Session["UserId"]) return HttpNotFound();
            return View("Invoice", booking);
        }

        public ActionResult BookingDetails(int? id)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            if (id == null) return RedirectToAction("Index");
            var booking = db.Bookings.Include(b => b.Car).FirstOrDefault(b => b.Id == id);
            if (booking == null || booking.UserId != (int)Session["UserId"]) return HttpNotFound();
            return View(booking);
        }

        public ActionResult UserProfile()
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            return View(db.Users.Find((int)Session["UserId"]));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateUserProfile(User model, string NewPassword, HttpPostedFileBase profileImage)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            var user = db.Users.Find(Session["UserId"]);
            if (user != null)
            {
                user.FullName = model.FullName; user.Phone = model.Phone; user.City = model.City;
                if (!string.IsNullOrEmpty(NewPassword)) { if (NewPassword.Length < 6) { TempData["Error"] = "Password too short"; return RedirectToAction("UserProfile"); } user.Password = NewPassword; }
                if (profileImage != null && profileImage.ContentLength > 0)
                {
                    string ext = Path.GetExtension(profileImage.FileName).ToLower();
                    string fileName = "User_" + user.Id + "_" + Guid.NewGuid() + ext;
                    profileImage.SaveAs(Path.Combine(Server.MapPath("~/Content/Users"), fileName));
                    user.ProfileImageUrl = "/Content/Users/" + fileName;
                    Session["UserImage"] = user.ProfileImageUrl;
                }
                db.Configuration.ValidateOnSaveEnabled = false; db.SaveChanges(); db.Configuration.ValidateOnSaveEnabled = true;
                Session["UserName"] = user.FullName;
                TempData["Success"] = "Profile updated successfully!";
            }
            return RedirectToAction("UserProfile");
        }

        public ActionResult CancelBooking(int id)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            var booking = db.Bookings.Find(id);
            if (booking != null && booking.UserId == (int)Session["UserId"])
            {
                if (booking.Status == "Pending" || (booking.Status == "Confirmed" && booking.StartDate > DateTime.Now))
                {
                    if (booking.PaymentStatus == "Paid") { if (RentACarApp.Models.PaymentGateway.ProcessRefund(booking.Id.ToString(), booking.TotalAmount)) { booking.PaymentStatus = "Refunded"; } }
                    booking.Status = "Cancelled";
                    db.SaveChanges();
                    TempData["Success"] = "Booking cancelled.";
                }
            }
            return RedirectToAction("Index");
        }
    }
}