using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentACarApp.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is required.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters.")]
        public string Password { get; set; }

        // --- CONFIRM PASSWORD LOGIC ---
        [NotMapped] // Database mein save nahi hoga
        [Required(ErrorMessage = "Confirm Password is required")]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; }

        // --- NEW UPDATES FOR REGISTRATION ---
        [Required(ErrorMessage = "Phone Number is required.")]
        [Phone(ErrorMessage = "Invalid Phone Number.")]
        public string Phone { get; set; }

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; }
        // ------------------------------------

        public string Role { get; set; } = "Customer";
        // Models/User.cs mein add karein
        public string ProfileImageUrl { get; set; }

        public bool IsVerified { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Forgot Password Fields
        public string ResetToken { get; set; }
        public DateTime? ResetTokenExpiry { get; set; }

        // Relationships
        public virtual ICollection<Booking> Bookings { get; set; }
        public virtual ICollection<Document> Documents { get; set; }
    }
}