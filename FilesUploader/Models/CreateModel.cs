using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// This is the model for Create Account Form / View
    /// </summary>
    public class CreateModel
    {
        [Display(Name = "Username")]
        [Required(ErrorMessage = "Please provide username")]
        public string Username { get; set; }

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please provide password")]
        public string Password { get; set; }

        [Display(Name = "Re-enter Password")]
        [Required(ErrorMessage = "Please re-enter the pasword")]
        public string PasswordRepeat { get; set; }

        [Display(Name = "Mobile")]
        [Required(ErrorMessage = "Please provide your mobile number")]
        public string Mobile { get; set; }

        [Display(Name = "Email")]
        [Required(ErrorMessage = "Please provide your email address")]
        public string Email { get; set; }

        // Captures bank account details
        public BankAccountForm BankAccountForm { get; set; }

        // User's local timezone is set here
        public string TimezoneName { get; set; }
    }
}