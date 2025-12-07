using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

// Models/ResetPasswordViewModel.cs
using System.ComponentModel.DataAnnotations;

namespace RentACarApp.Models
{
    public class ResetPasswordViewModel
    {
        [Required]
        public string Token { get; set; }

        [Required]
        [MinLength(6)]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; }
    }
}