using RentACarApp.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Xml.Linq;

namespace RentACarApp.Data
{
    public class RentACarDbContext : DbContext
    {
        // "RentACarDB" connection string ka naam hai jo hum Web.config mein dalenge
        public RentACarDbContext() : base("name=RentACarDB")
        {
        }

        // Ye tables Database mein banenge
        public DbSet<User> Users { get; set; }
        public DbSet<Car> Cars { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<ContactMessage> ContactMessages { get; set; }
        public DbSet<CarImage> CarImages { get; set; }
    }
}