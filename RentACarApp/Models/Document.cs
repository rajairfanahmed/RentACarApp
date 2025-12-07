using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentACarApp.Models
{
    public class Document
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        public string DocumentType { get; set; } // CNIC_Front, License
        public string ImagePath { get; set; }
        public string Status { get; set; } = "Pending";

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        [ForeignKey("UserId")]
        public virtual User User { get; set; }
    }
}