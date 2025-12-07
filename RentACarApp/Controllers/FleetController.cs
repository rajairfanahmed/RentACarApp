using RentACarApp.Data;
using RentACarApp.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace RentACarApp.Controllers
{
    public class FleetController : Controller
    {
        private RentACarDbContext db = new RentACarDbContext();

        // --- LUHN ALGORITHM (International Card Validation) ---
        private bool IsValidCreditCard(string cardNo)
        {
            if (string.IsNullOrWhiteSpace(cardNo)) return false;

            // Remove spaces and dashes
            cardNo = cardNo.Replace(" ", "").Replace("-", "");

            // Check if numeric and valid length (13-19 digits usually)
            if (!long.TryParse(cardNo, out _)) return false;
            if (cardNo.Length < 13 || cardNo.Length > 19) return false;

            int sum = 0;
            bool alternate = false;
            for (int i = cardNo.Length - 1; i >= 0; i--)
            {
                int n = int.Parse(cardNo.Substring(i, 1));
                if (alternate)
                {
                    n *= 2;
                    if (n > 9) n = (n % 10) + 1;
                }
                sum += n;
                alternate = !alternate;
            }
            return (sum % 10 == 0);
        }

        // GET: Fleet
        // Inside FleetController.cs

        // 1. GET: Fleet (Pass Params for Persistence)
        public ActionResult Index(string location, DateTime? startDate, DateTime? endDate)
        {
            var carsQuery = db.Cars.Where(c => c.IsAvailable == true);

            if (startDate != null && endDate != null)
            {
                var bookedCarIds = db.Bookings
                    .Where(b => (b.Status == "Confirmed" || b.Status == "Pending") &&
                                (startDate <= b.EndDate && endDate >= b.StartDate))
                    .Select(b => b.CarId).ToList();

                carsQuery = carsQuery.Where(c => !bookedCarIds.Contains(c.Id));
            }

            // --- FIX: Pass Search Params to View ---
            ViewBag.Location = location;
            ViewBag.Start = startDate?.ToString("yyyy-MM-dd");
            ViewBag.End = endDate?.ToString("yyyy-MM-dd");

            return View(carsQuery.ToList());
        }

        // 2. GET: Details (Accept Params)
        public ActionResult Details(int? id, string location, string startDate, string endDate)
        {
            if (id == null) return RedirectToAction("Index");
            var car = db.Cars.Include("CarImages").FirstOrDefault(c => c.Id == id);
            if (car == null) return HttpNotFound();

            // --- FIX: Pass Params Forward to Checkout ---
            ViewBag.Location = location;
            ViewBag.Start = startDate;
            ViewBag.End = endDate;

            return View(car);
        }

        // GET: Checkout
        public ActionResult Checkout(int? id, string Location, DateTime? StartDate, DateTime? EndDate)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");
            if (id == null) return RedirectToAction("Index");

            var car = db.Cars.Find(id);
            if (car == null) return HttpNotFound();

            ViewBag.SelectedLocation = Location;
            ViewBag.SelectedStart = StartDate?.ToString("yyyy-MM-dd");
            ViewBag.SelectedEnd = EndDate?.ToString("yyyy-MM-dd");

            return View(car);
        }

        // POST: Confirm Booking
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ConfirmBooking(int CarId, DateTime StartDate, DateTime EndDate, string Location, string CardNumber, string CVC)
        {
            if (Session["UserId"] == null) return RedirectToAction("Login", "Account");

            var car = db.Cars.Find(CarId);
            if (car == null) return HttpNotFound();

            // 1. Date Validation
            if (StartDate < DateTime.Today || EndDate < StartDate)
            {
                TempData["Error"] = "Invalid dates selected.";
                return RedirectToAction("Checkout", new { id = CarId });
            }

            // 2. Availability Check
            bool isAlreadyBooked = db.Bookings.Any(b =>
                b.CarId == CarId &&
                b.Status != "Rejected" &&
                b.Status != "Cancelled" &&
                ((StartDate <= b.EndDate && EndDate >= b.StartDate))
            );

            if (isAlreadyBooked)
            {
                TempData["Error"] = "Sorry! This car is already booked for these dates.";
                return RedirectToAction("Checkout", new { id = CarId, Location = Location, StartDate = StartDate, EndDate = EndDate });
            }

            // 3. Card Validation (Strict Check)
            if (!IsValidCreditCard(CardNumber))
            {
                TempData["Error"] = "Invalid Credit Card Number. Please check again.";
                return RedirectToAction("Checkout", new { id = CarId, Location = Location, StartDate = StartDate, EndDate = EndDate });
            }

            // 4. Save Booking
            int days = (EndDate - StartDate).Days;
            if (days < 1) days = 1;
            decimal totalAmount = car.DailyRate * days;

            Booking newBooking = new Booking
            {
                UserId = (int)Session["UserId"],
                CarId = CarId,
                StartDate = StartDate,
                EndDate = EndDate,
                TotalAmount = totalAmount,
                Location = Location,
                Status = "Pending",
                PaymentStatus = "Paid",
                BookingDate = DateTime.Now
            };

            db.Bookings.Add(newBooking);
            db.SaveChanges();

            return RedirectToAction("BookingSuccess", "Account");
        }
    }
}