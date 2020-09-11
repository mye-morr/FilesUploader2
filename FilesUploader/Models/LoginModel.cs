using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FilesUploader.Models
{
    /// <summary>
    /// This is the model for Login Form / View
    /// </summary>
    public class LoginModel
    {
        [Display(Name = "Username")]
        [Required(ErrorMessage = "Please provide username")]
        public string Username { get; set; }

        [Display(Name = "Password")]
        [Required(ErrorMessage = "Please provide password")]
        public string Password { get; set; }
    }
}