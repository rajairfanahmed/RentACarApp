using RentACarApp.Data;
using RentACarApp.Models;
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;

namespace RentACarApp.Controllers
{
    public class AccountController : Controller
    {
        private RentACarDbContext db = new RentACarDbContext();

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try { return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(250)); }
            catch (RegexMatchTimeoutException) { return false; }
        }

        public ActionResult Login()
        {
            if (Session["UserId"] != null) return RedirectToAction("Index", "Dashboard");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password, bool rememberMe = false)
        {
            if (!IsValidEmail(email)) { ViewBag.Error = "Please enter a valid email address."; return View(); }

            var user = db.Users.FirstOrDefault(u => u.Email == email);

            if (user == null) { ViewBag.Error = "User does not exist. Please sign up first."; return View(); }
            if (user.Password != password) { ViewBag.Error = "Incorrect Password. Please try again."; return View(); }

            // --- UPDATED SESSION SETTINGS ---
            Session["UserId"] = user.Id;
            Session["UserName"] = user.FullName;
            Session["UserRole"] = user.Role;
            Session["UserImage"] = user.ProfileImageUrl;

            // FIX: Status Sidebar ke liye zaroori hai
            Session["IsVerified"] = user.IsVerified;

            if (rememberMe)
            {
                HttpCookie cookie = new HttpCookie("RememberMeCookie");
                cookie.Value = user.Id.ToString();
                cookie.Expires = DateTime.Now.AddDays(30);
                cookie.HttpOnly = true;
                Response.Cookies.Add(cookie);
            }

            if (user.Role == "Admin") return RedirectToAction("Index", "Admin");
            return RedirectToAction("Index", "Dashboard");
        }

        // ... (Register, ForgotPassword, Logout waghaira same rahenge) ...
        public ActionResult Register() { return View(); }
        [HttpPost][ValidateAntiForgeryToken] public ActionResult Register(User user) { if (ModelState.IsValid) { if (!IsValidEmail(user.Email)) { ViewBag.Message = "Invalid email format."; return View(user); } var existingUser = db.Users.FirstOrDefault(u => u.Email == user.Email); if (existingUser != null) { ViewBag.Message = "Email already exists! Please login."; return View(user); } user.Role = "Customer"; user.IsVerified = false; user.CreatedAt = DateTime.Now; db.Users.Add(user); db.SaveChanges(); return RedirectToAction("Login"); } return View(user); }
        public ActionResult ForgotPassword() { return View(); }
        [HttpPost] public ActionResult ForgotPassword(string email) { var user = db.Users.FirstOrDefault(u => u.Email == email); if (user == null) { ViewBag.Error = "User not found."; return View(); } string token = Guid.NewGuid().ToString(); user.ResetToken = token; user.ResetTokenExpiry = DateTime.Now.AddHours(1); db.Configuration.ValidateOnSaveEnabled = false; db.SaveChanges(); db.Configuration.ValidateOnSaveEnabled = true; ViewBag.Success = "Reset link generated: " + Url.Action("ResetPassword", "Account", new { token = token }, Request.Url.Scheme); return View(); }
        public ActionResult ResetPassword(string token) { var user = db.Users.FirstOrDefault(u => u.ResetToken == token && u.ResetTokenExpiry > DateTime.Now); if (user == null) { ViewBag.Error = "Invalid Token"; return View("Error"); } return View(new ResetPasswordViewModel { Token = token }); }
        [HttpPost][ValidateAntiForgeryToken] public ActionResult ResetPassword(ResetPasswordViewModel model) { if (!ModelState.IsValid) return View(model); var user = db.Users.FirstOrDefault(u => u.ResetToken == model.Token && u.ResetTokenExpiry > DateTime.Now); if (user == null) { ViewBag.Error = "Invalid Token"; return View(model); } user.Password = model.Password; user.ResetToken = null; db.Configuration.ValidateOnSaveEnabled = false; db.SaveChanges(); db.Configuration.ValidateOnSaveEnabled = true; return RedirectToAction("Login"); }
        public ActionResult Logout() { Session.Clear(); Session.Abandon(); if (Request.Cookies["RememberMeCookie"] != null) { var c = new HttpCookie("RememberMeCookie"); c.Expires = DateTime.Now.AddDays(-1); Response.Cookies.Add(c); } return RedirectToAction("Index", "Home"); }
        public ActionResult BookingSuccess() { return View(); }
    }
}