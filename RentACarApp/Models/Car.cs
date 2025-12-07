using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;

namespace RentACarApp.Models
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } // e.g. Toyota Fortuner

        [Required]
        public string Brand { get; set; }

        [Required]
        public string Category { get; set; } // SUV, Sedan

        [Required]
        public decimal DailyRate { get; set; }

        public string ImageUrl { get; set; }

        public virtual ICollection<CarImage> CarImages { get; set; }

        // Specs
        public string ModelYear { get; set; }
        public string Transmission { get; set; }
        public string FuelType { get; set; }
        public int Seats { get; set; }

        // Features
        public bool HasAC { get; set; }
        public bool HasGPS { get; set; }
        public bool HasBluetooth { get; set; }
        public bool HasSunroof { get; set; }

        public bool IsAvailable { get; set; } = true;
    }
}