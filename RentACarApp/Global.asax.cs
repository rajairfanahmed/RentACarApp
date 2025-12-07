using RentACarApp.Data; // Ensure you have this using statement
using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace RentACarApp
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
        }

        // Add this method to handle Auto-Login via Cookie
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            // Check if Session is new/empty but Cookie exists
            // Note: Session is not fully available in BeginRequest, so we might need to use AcquireRequestState
        }

        // Use AcquireRequestState to access Session safely
        protected void Application_AcquireRequestState(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;

            // Check if session exists and is new (user not logged in via session yet)
            if (context != null && context.Session != null && context.Session["UserId"] == null)
            {
                // Check for the RememberMe cookie
                HttpCookie cookie = context.Request.Cookies["RememberMeCookie"];
                if (cookie != null)
                {
                    int userId;
                    if (int.TryParse(cookie.Value, out userId))
                    {
                        // Use a dedicated context or logic to find user
                        // We instantiate the DbContext here directly
                        using (var db = new RentACarDbContext())
                        {
                            var user = db.Users.FirstOrDefault(u => u.Id == userId);
                            if (user != null)
                            {
                                // Re-create the session
                                context.Session["UserId"] = user.Id;
                                context.Session["UserName"] = user.FullName;
                                context.Session["UserRole"] = user.Role;
                            }
                        }
                    }
                }
            }
        }
    }
}