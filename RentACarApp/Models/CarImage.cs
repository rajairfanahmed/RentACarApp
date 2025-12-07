using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentACarApp.Models
{
    public class CarImage
    {
        [Key]
        public int Id { get; set; }

        public int CarId { get; set; }

        public string ImageUrl { get; set; }

        [ForeignKey("CarId")]
        public virtual Car Car { get; set; }
    }
}